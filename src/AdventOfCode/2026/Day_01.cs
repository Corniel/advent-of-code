namespace Advent_of_Code_2026;

/// <summary>
/// There is list of numbers.
///
/// Part one: Find the product of the 3 most common numbers.
/// Part two: Find the product of the 3 least common numbers.
/// </summary>
[Category(Category.Computation)]
public class Day_01
{
    [Example(answer: 186276, Example._1)]
    [Puzzle(answer: 128108430, O.μs10)]
    public int part_one(Ints numbers) => ItemCounter.New(numbers).OrderDescending().Take(3).Select(kvp => kvp.Item).Product();

    [Example(answer: 193050, Example._1)]
    [Puzzle(answer: 511511116, O.μs10)]
    public int part_two(Ints numbers) => ItemCounter.New(numbers).Order().Take(3).Select(kvp => kvp.Item).Product();
}
