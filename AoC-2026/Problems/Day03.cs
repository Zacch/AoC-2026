using AoC_2026.Utilities;

namespace AoC_2026.Problems;

public class Day03
{
    public (long, long) Solve(string[] input)
    {
        var width = input[0].Length;
        var height = input.Length;

        return (Part1(input, width, height), Part2(input, width, height));
    }
    
    private static int Part1(string[] input, int width, int height)
    {
        var part2 = 0;
        for (var x0 = 0; x0 < width - 1; x0++)
        for (var x1 = x0 + 1; x1 < width; x1++)
        for (var y0 = 0; y0 < height - 1; y0++)
        for (var y1 = y0 + 1; y1 < height; y1++)
            if (x1 - x0 == y1 - y0 &&
                input[y0][x0] == '#' && 
                input[y0][x1] == '#' && 
                input[y1][x0] == '#' && 
                input[y1][x1] == '#')
                part2++;
        return part2;
    }

    private static int Part2(string[] input, int width, int height)
    {
        var part2 = 0;
        var size = Math.Max(width, height);
        var detected = new HashSet<Tetraeder>();

        for (var x = 0; x < width - 1; x++)
        for (var y = 0; y < height - 1; y++)
        for (var dx = 0; dx < size; dx++)
        for (var dy = 0; dy < size; dy++)
        {
            if (dx == 0 && dy == 0) continue;
            if (!IsTree(x, y, input, width, height)) continue;
            var x1 = x + dx;
            var y1 = y + dy;
            if (!IsTree(x1, y1, input, width, height)) continue;
            var x2 = x1 - dy;
            var y2 = y1 + dx;
            if (!IsTree(x2, y2, input, width, height)) continue;
            var x3 = x2 - dx;
            var y3 = y2 - dy;
            if (!IsTree(x3, y3, input, width, height)) continue;
            {
                var tetraeder = new Tetraeder(
                    new Point(x, y), new Point(x1, y1), new Point(x2, y2),  new Point(x3, y3));
                if (detected.Any(t => t == tetraeder)) continue; 
                detected.Add(tetraeder);
                part2++;
            }
        }
        return part2;
    }

    private static bool IsTree(int x, int y, string[] input, int width, int height)
    {
        if (x < 0 || x >= width) return false;
        if (y < 0 || y >= height) return false;
        return input[y][x] == '#';
    }
}