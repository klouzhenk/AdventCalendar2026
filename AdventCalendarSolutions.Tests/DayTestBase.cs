using Xunit.Abstractions;

namespace AdventCalendarSolutions.Tests;

public abstract class DayTestBase<TDay>(ITestOutputHelper outputHelper) where TDay : IDay, new()
{
    protected readonly TDay Day = new();
    protected readonly ITestOutputHelper OutputHelper = outputHelper;

    protected string[] Example => Load($"{DayName}_example.txt");

    protected string[] Input => Load($"{DayName}.txt");

    private static string DayName => typeof(TDay).Name.ToLowerInvariant();

    private static string[] Load(string filename)
    {
        var path = Path.Combine("Inputs", filename);
        return File.ReadAllLines(path)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToArray();
    }
}
