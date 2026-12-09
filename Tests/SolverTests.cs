using Advent;

namespace Tests;

public class SolverTests
{
    [Fact]
    public async Task Day01_SolvePart1_ReturnsCorrectAnswer()
    {
        var result = await Day01.SolvePart1(@"Inputs\day01_test.txt");
        Assert.Equal(186276, result);
    }

    [Fact]
    public async Task Day01_SolvePart2_ReturnsCorrectAnswer()
    {
        var result = await Day01.SolvePart2(@"Inputs\day01_test.txt");
        Assert.Equal(193050, result);
    }
}
