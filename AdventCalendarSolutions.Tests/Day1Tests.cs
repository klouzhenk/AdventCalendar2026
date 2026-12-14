using AdventCalendarSolutions.Solutions;
using Xunit.Abstractions;

namespace AdventCalendarSolutions.Tests;

public class Day1Tests(ITestOutputHelper outputHelper) : DayTestBase<Day1>(outputHelper)
{
    [Fact]
    public void Part1_Example_ShouldReturnExpectedResult()
    {
        // Arrange & Act
        var calculatedNumber = Day.Part1(Example);

        // Assert
        Assert.Equal("186276", calculatedNumber);
    }

    [Fact]
    public void Part1_RealInput_ShouldReturnExpectedResult()
    {
        // Arrange & Act
        var calculatedNumber = Day.Part1(Input);

        // Assert
        OutputHelper.WriteLine(calculatedNumber);
    }

    [Fact]
    public void Part2_Example_ShouldReturnExpectedResult()
    {
        // Arrange & Act
        var calculatedNumber = Day.Part2(Example);

        // Assert
        Assert.Equal("193050", calculatedNumber);
    }

    [Fact]
    public void Part2_RealInput_ShouldReturnExpectedResult()
    {
        // Arrange & Act
        var calculatedNumber = Day.Part2(Input);

        // Assert
        OutputHelper.WriteLine(calculatedNumber);
    }
}
