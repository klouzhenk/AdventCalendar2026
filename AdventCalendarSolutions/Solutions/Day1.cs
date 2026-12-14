namespace AdventCalendarSolutions.Solutions;

public class Day1 : IDay
{
    const int NumbersToTake = 3;

    public string Part1(string[] input)
    {
        var numbers = new int[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            if (int.TryParse(input[i].Trim(), out numbers[i])) continue;
            throw new FormatException($"Line {i + 1} is not correct number: '{input[i]}'");
        }

        var groups = new Dictionary<int, int>();
        foreach (var n in numbers)
        {
            groups[n] = groups.GetValueOrDefault(n) + 1;
        }

        if (groups.Count < NumbersToTake)
            throw new Exception("There is no enough numbers to solve the task");

        var aggregatedNumbers = groups
            .OrderByDescending(pair => pair.Value)
            .Take(NumbersToTake)
            .Aggregate(1L, (accumulated, pair) => accumulated * pair.Key);

        return aggregatedNumbers.ToString();
    }

    public string Part2(string[] input)
    {
        var numbers = new int[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            if (int.TryParse(input[i].Trim(), out numbers[i])) continue;
            throw new FormatException($"Line {i + 1} is not correct number: '{input[i]}'");
        }

        var groups = new Dictionary<int, int>();
        foreach (var n in numbers)
        {
            groups[n] = groups.GetValueOrDefault(n) + 1;
        }

        if (groups.Count < NumbersToTake)
            throw new Exception("There is no enough numbers to solve the task");

        var aggregatedNumbers = groups
            .OrderBy(pair => pair.Value)
            .Take(NumbersToTake)
            .Aggregate(1L, (accumulated, pair) => accumulated * pair.Key);

        return aggregatedNumbers.ToString();
    }
}
