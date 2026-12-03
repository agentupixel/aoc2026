namespace AdventOfCode;

public class Day3 : IDay
{
    private List<Square> GetAllSquares(bool isSample)
    {
                var fileName = Helpers.FileNameBuilder(GetType(), isSample);
        var content = File.ReadAllLines(Path.Combine("resources",fileName));
        List<Point> trees = [];
        for(int i = 0; i < content.Length; i++)
        {
            var line = content[i];
            for(int j = 0; j < line.Length; j++)
            {
                if(content[i][j] == '#')
                {
                    trees.Add(new Point(i, j));
                }
            }
        }
        Dictionary<Point, List<(Point, double)>> distances = [];
        foreach(var tree in trees)
        {
            distances[tree] = trees
                .Where(t => !t.Equals(tree))
                .Select(t => (t, tree.DistanceTo(t)))
                .OrderBy(t => t.Item2)
                .ToList();
        }
        List<Square> squares = [];
        var treesByLine = trees.GroupBy(t => t.Y).OrderBy(g => g.Key).ToList();
        for(int i = 0; i < treesByLine.Count; i++)
        {
            for(int j = 0; j < treesByLine[i].Count(); j++)
            {
                var initial = treesByLine[i].ElementAt(j);
                var currentDistances = distances[initial];

                var groupedByDistance = currentDistances.GroupBy(t => t.Item2).OrderBy(g => g.Key).ToList();
                
                foreach(var group in groupedByDistance)
                {
                    if(group.Count() < 2)
                    {
                        continue;
                    }

                    Dictionary<Point, List<Point>> sameDistances = [];

                    foreach(var tree in group)
                    {
                        var matchingDistances = distances[tree.Item1].Where(t => t.Item2 == group.Key && !t.Item1.Equals(tree.Item1)).ToList();
                        sameDistances[tree.Item1] = matchingDistances.Select(t => t.Item1).ToList();
                    }

                    var otherCornerCandidateDistance = Math.Sqrt(Math.Pow(group.Key, 2) + Math.Pow(group.Key, 2));
                    var otherCornerCandidates = distances[initial].Where(t => Math.Round(t.Item2, 10) == Math.Round(otherCornerCandidateDistance, 10)).Select(t => t.Item1).ToList();
                    List<Square> foundSquares = [];
                    foreach(var candidate in otherCornerCandidates)
                    {
                        if(group.Count(g => g.Item1.DistanceTo(candidate) == group.Key) == 2)
                        {
                            var twoCorners = group.Where(g => g.Item1.DistanceTo(candidate) == group.Key).Select(g => g.Item1).ToList();
                            var allCorners = new List<Point>() { initial, candidate };
                            allCorners.AddRange(twoCorners);
                            allCorners = allCorners.OrderBy(p => p.Y).ThenBy(p => p.X).ToList();
                            foundSquares.Add(new Square(allCorners[0], allCorners[1], allCorners[2], allCorners[3]));
                            
                        }
                    }
                    squares.AddRange(foundSquares);
                }
            }
        }

        return squares.Distinct().ToList();
    }

    public object Part1(bool isSample)
    {
        var allSquares = GetAllSquares(isSample);
        return allSquares.Count(s => s.TopLeft.Y == s.TopRight.Y);
    }

    public object Part2(bool isSample)
    {
        return GetAllSquares(isSample).Count;
    }

    private readonly struct Square(Point topLeft, Point topRight, Point bottomLeft, Point bottomRight)
    {
        public Point TopLeft { get; } = topLeft;
        public Point TopRight { get; } = topRight;
        public Point BottomLeft { get; } = bottomLeft;
        public Point BottomRight { get; } = bottomRight;
    }

    private readonly struct Point(int y, int x)
    {
        public int X { get; } = x;
        public int Y { get; } = y;

        public double DistanceTo(Point other)
        {
            return Math.Sqrt(Math.Pow(other.X - X, 2) + Math.Pow(other.Y - Y, 2));
        }
    }
}
