using fr = System.Func<SmartAss.Numerics.NumericRanges<long>, SmartAss.Numerics.NumericRanges<long>>;
using fx = System.Func<long, long>;
using ranges = SmartAss.Numerics.NumericRanges<long>;

namespace Advent_of_Code_2026;

/// <summary>
/// Excecute a set of (partly conditional) functions.
/// 
/// Part one: Find the output by providing 2026.
/// Part two: Find the number of allowed inputs that result in 2026.
/// </summary>
[Category(Category.ExpressionEvaluation)]
public class Day_11
{
    [Example(answer: 3545, Example._1)]
    [Puzzle(answer: 38347073L, O.ns100)]
    public long part_one(Inputs<fx> fxs) => fxs.Aggregate(2026L, (x, fx) => fx(x));

    [Example(answer: 40, Example._1)]
    [Puzzle(answer: 144549295777798, O.ms10)]
    public long part_two(Lines lines) 
    {
        ranges ranges = [2026..2026];
        return lines.Reversed().Select(Inverse).Aggregate(ranges, (r, rx) => rx(r)).Size;
    }

    // 𝑓x = C - x => x = C - 𝑓x
    public static ranges CmX(long C, ranges ranges) => [.. ranges.Select(r => -r + C)];

    // 𝑓x = x + C => x = 𝑓x - C
    public static ranges XpC(ranges ranges, long C) => [.. ranges.Select(r => r - C)];

    public static ranges Condition(ranges ranges, fr fr, Predicate<long> when)
    {
        return [.. ranges.SelectMany(Ranges)];

        // 𝑓x = fx(x) if condition(x), else x.
        // Inverse: x = fx⁻¹(𝑓x) when the condition holds,
        // and x = 𝑓x when it does not.
        IEnumerable<Int64Range> Ranges(Int64Range range) =>
        [
            .. fr([range]).Select(r => Flip(r, when)),
            Flip(range, x => !when(x)),
        ];

        static Int64Range Flip(Int64Range range, Predicate<long> when)
        {
            var (lo, hi) = range;
            var atLo = when(lo);
            
            // No flipping
            if (atLo == when(hi))
                return atLo ? range : Int64Range.Empty;

            // The condition is a half-line (> or <), find the flip.
            while (lo < hi)
            {
                var mid = (long)(lo + ((Int128)hi - lo) / 2);
                if (when(mid) == atLo) lo = mid + 1;
                else hi = mid;
            }

            // [Lower..lower - 1] has the same outcome as the lower bound.
            return atLo
                ? new(range.Lower, lo - 1)
                : new(lo, range.Upper);
        }
    }

    static fr Inverse(string s)
    {
        var p = s[5..].SpaceSeparated(); var n = array(s.Int64s());

        fr fr = p[1] is "+" ? r => XpC(r, n[0]) : r => CmX(n[0], r);

        return (p.Count is 7) switch
        {
            true when p[5] is ">" => r => Condition(r, fr, x => x > n[1]),
            true when p[5] is "<" => r => Condition(r, fr, x => x < n[1]),
            _ => fr,
        };
    }

    static fx Parse(string s)
    {
        var p = s[5..].SpaceSeparated(); var n = array(s.Int64s());

        // 𝑓x = x + C or 𝑓x = C - x
        fx fx = p[1] is "+" ? x => x + n[0] : x => n[0] - x;

        return (p.Count is 7) switch
        {
            true when p[5] is ">" => x => x > n[1] ? fx(x) : x,
            true when p[5] is "<" => x => x < n[1] ? fx(x) : x,
            _ => fx,
        };
    }
}
