namespace AdventOfCode;

public class Day2 : IDay
{
    public object Part1(bool isSample)
    {
        var fileName = Helpers.FileNameBuilder(GetType(), isSample);
        var content = File.ReadAllText(Path.Combine("resources",fileName));
        const string program = "roygbvroygbv";
        int currentPosition = 0;
        int totalDistance = 0;
        var partialProgram = program[currentPosition..];
        foreach(var c in content)
        {
            partialProgram = partialProgram[currentPosition..];
            var targetPosition = partialProgram.IndexOf(c);
            if(targetPosition == 0)
            {
                targetPosition = partialProgram.LastIndexOf(c);
            }
            totalDistance += targetPosition;
            currentPosition = targetPosition;
            if(program.IndexOf(c) < targetPosition)
            {
                partialProgram = program[program.IndexOf(c)..];
                currentPosition = 0;
            }
        }

        return totalDistance;
    }

    public object Part2(bool isSample)
    {
        Dictionary<char, int> colorToIndex = new()
        {
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },
            { 'r', 6 },
        };
        var fileName = Helpers.FileNameBuilder(GetType(), isSample);
        var content = File.ReadAllText(Path.Combine("resources",fileName));
        const string program = "roygbvroygbv";
        var pairs = content
            .Select(c => new KeyValuePair<char, int>(c, colorToIndex[c]))
            .OrderByDescending(p => p.Value)
            .Select(p => p.Key)
            .ToList();
        Console.WriteLine(new string(pairs.ToArray()));
        int currentPosition = 0;
        int totalDistance = 0;
        var partialProgram = program[currentPosition..];
        foreach(var c in pairs)
        {
            partialProgram = partialProgram[currentPosition..];
            var targetPosition = partialProgram.IndexOf(c);
            if(targetPosition == 0)
            {
                targetPosition = partialProgram.LastIndexOf(c);
            }
            totalDistance += targetPosition;
            currentPosition = targetPosition;
            if(program.IndexOf(c) < targetPosition)
            {
                partialProgram = program[program.IndexOf(c)..];
                currentPosition = 0;
            }
        }

        return totalDistance;
    }
}
