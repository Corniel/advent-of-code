using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Validators;
using System.Reflection;
using System.Threading;

namespace Advent_of_Code.Benchmarking;

public class Benchmark
{
    /// <summary>The number of puzzle runs performed by one benchmark invocation.</summary>
    internal static int OperationsPerInvoke => Volatile.Read(ref operationsPerInvoke);
    private static int operationsPerInvoke = 1;

    protected Benchmark() { }

    public AdventPuzzle Puzzle 
    {
        get;
        protected init 
        {
            field = value;
            Method = Puzzle.Method;
            Input = Puzzle.Input;
        }
    }

    public MethodInfo Method { get; private init; }
    
    public object[] Input { get; private init; }

    /// <summary>The number of puzzle runs per benchmark invocation should ensure more stable results.</summary>
    public int Iterations => IterationsFor(Puzzle.Order);

    /// <summary>The number of puzzle runs per benchmark invocation should ensure more stable results.</summary>
    internal static int IterationsFor(O order) => order switch
    {
        O.ns10 /*..*/ => 50_000,
        O.ns100 /*.*/ => 05_000,
        O.μs /*....*/ => 00_500,
        O.μs10 /*..*/ => 00_050,
        O.μs100 /*.*/ => 00_005,
        _ => 1,
    };

    public override string ToString() => $"Benchmark {Puzzle.Date}";

    public static IEnumerable<BenchmarkResult> Run(IEnumerable<AdventPuzzle> puzzles, int repeat)
    {
        var config = new ManualConfig()
            .WithOptions(ConfigOptions.DisableOptimizationsValidator)
            .AddValidator(JitOptimizationsValidator.DontFailOnError)
            .AddLogger(BenchmarkDotNet.Loggers.ConsoleLogger.Default)
            .AddColumnProvider(DefaultColumnProviders.Instance)
            .AddColumn(StatisticColumn.Min);

        for(var r = 0; r < repeat; r++)
        {
            foreach (var res in puzzles.Select(p => Run(p, config)).OfType<BenchmarkResult>())
                yield return res;
        }
    }

    public static BenchmarkResult? Run(AdventPuzzle puzzle, ManualConfig config)
    {
        try
        {
            Volatile.Write(ref operationsPerInvoke, IterationsFor(puzzle.Order));
            var summary = BenchmarkRunner.Run(Typed(puzzle), config);
            var column = summary.Table.Columns.Single(c => c.Header == "Min");
            return new BenchmarkResult(puzzle, string.Join("; ", column.Content));
        }
        catch (Exception x)
        {
            x.Console();
            return null;
        }
    }

    private static Type Typed(AdventPuzzle puzzle)
        => puzzle.Date.Part == 1
        ? typeof(Benchmark_One<>).MakeGenericType(puzzle.Method.DeclaringType!)
        : typeof(Benchmark_Two<>).MakeGenericType(puzzle.Method.DeclaringType!);
}

[InProcess]
public abstract class Benchmark<T> : Benchmark where T : class, new()
{
    private readonly T Instance = new();

    protected abstract int Part { get; }

    protected Benchmark() => Puzzle = AdventPuzzles.Load([typeof(T)]).Single(p => p.Date.Part == Part);

    [SolveBenchmark]
    public object? Solve()
    {
        object? result = null;
        for(var i = 0; i < Iterations; i ++)
            result = Method.Invoke(Instance, Input);
        return result;
    }
}

public class Benchmark_One<T> : Benchmark<T> where T : class, new()
{
    protected override int Part => 1;
}

public class Benchmark_Two<T> : Benchmark<T> where T : class, new()
{
    protected override int Part => 2;
}

/// <summary>
/// Tells BenchmarkDotNet how many puzzle runs one invocation performs, so that the
/// reported timings are per puzzle run instead of per (batched) invocation.
/// </summary>
/// <remarks>
/// An attribute can only take compile-time constants, so the count is read from
/// <see cref="Benchmark.OperationsPerInvoke"/>, which is set right before a run.
/// </remarks>
[AttributeUsage(AttributeTargets.Method)]
public sealed class SolveBenchmarkAttribute : BenchmarkAttribute
{
    public SolveBenchmarkAttribute() => OperationsPerInvoke = Benchmark.OperationsPerInvoke;
}
