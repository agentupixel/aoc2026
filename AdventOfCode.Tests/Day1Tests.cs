namespace AdventOfCode.Tests;

[TestFixture]
public class Day1Tests
{
    [Test]
    public void Part1Test()
    {
        Assert.That(new Day1().Part1(true), Is.EqualTo(186276));
    }

    [Test]
    public void Part2Test()
    {
        Assert.That(new Day1().Part2(true), Is.EqualTo(193050));
    }
}
