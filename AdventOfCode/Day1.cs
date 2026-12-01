namespace AdventOfCode;

public class Day1 : IDay
{
    public object Part1(bool isSample)
    {
        var fileName = Helpers.FileNameBuilder(GetType(), isSample);
        var content = File.ReadAllLines(Path.Combine("resources",fileName));
        var ids = content.Select(int.Parse).ToList();
        var selectedIds = ids
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Take(3)
            .Select(x => x.Key)
            .ToList();
        return selectedIds.Aggregate(1, (x, y) => x * y);
    }

    public object Part2(bool isSample)
    {
                var fileName = Helpers.FileNameBuilder(GetType(), isSample);
        var content = File.ReadAllLines(Path.Combine("resources",fileName));
        var ids = content.Select(int.Parse).ToList();
        var selectedIds = ids
            .GroupBy(x => x)
            .OrderBy(x => x.Count())
            .Take(3)
            .Select(x => x.Key)
            .ToList();
        return selectedIds.Aggregate(1, (x, y) => x * y);
    }
}
