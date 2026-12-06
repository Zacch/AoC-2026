namespace AoC_2026.Problems;

public class Day01
{
    public (long, long) Solve(string[] input)
    {
        var frequencies = new Dictionary<string, int>();
        foreach (var line in input)
        {
            if (!frequencies.TryAdd(line, 1))
                frequencies[line]++;
        }

        var ordered =frequencies.OrderBy(x => x.Value).ToList();
        var reversed = frequencies.Reverse().ToList();
        var part1 = int.Parse(reversed.First().Key) * 
                    int.Parse(reversed.Skip(1).First().Key) * 
                    int.Parse(reversed.Skip(2).First().Key);
        var part2 = int.Parse(ordered.First().Key) * 
                    int.Parse(ordered.Skip(1).First().Key) * 
                    int.Parse(ordered.Skip(2).First().Key);
        return (part1, part2);
    }
}