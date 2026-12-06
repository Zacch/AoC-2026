using System.Text;

namespace AoC_2026.Problems;

public class Day02
{
    private const string Waypoints = "roygbvroygbv";

    public (long, long) Solve(string[] input)
    {
        var reorderedInput = Reorder(input[0]);

        return (CalculateDistance(input[0]), CalculateDistance(reorderedInput));
    }

    private string Reorder(string input)
    {
        var counts = new Dictionary<char, int>();
        foreach (var c in input)
        {
            if (!counts.TryAdd(c, 1))
                counts[c]++;
        }
        var output = new StringBuilder();
        foreach (var c in "rvbgyo") // 
        {
            if (counts.TryGetValue(c, out var count))
                output.Append(new string(c, count));
        }
        return output.ToString();
    }

    private static long CalculateDistance(string input)
    {
        var distance = 0L;
        var lastWaypoint = 'r';
        foreach (var c in input.ToCharArray())
        {
            var start = Waypoints.IndexOf(lastWaypoint);
            var x = Waypoints[start..];
            var end = x.IndexOf(c);
            if (end == 0) end = 6;
            distance += end;
            lastWaypoint = c;
        }

        return distance;
    }
}