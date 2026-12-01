namespace AOC26;

public class Day01 : BaseDay
{
    private readonly IEnumerable<string> _input;

    public Day01()
    {
        _input = FileReader.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => ValueTask.FromResult(_input.Select(int.Parse)
                                                         .GroupBy(val => val)
                                                         .OrderByDescending(group => group.Count())
                                                         .Take(3)
                                                         .Aggregate(1L, (agg, group) => agg * group.Key)
                                                         .ToString());

    public override ValueTask<string> Solve_2() => ValueTask.FromResult(_input.Select(int.Parse)
                                                         .GroupBy(val => val)
                                                         .OrderBy(group => group.Count())
                                                         .Take(3)
                                                         .Aggregate(1L, (agg, group) => agg * group.Key)
                                                         .ToString());
}
