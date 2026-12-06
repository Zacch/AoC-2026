namespace AoC_2026.Problems;

public class Day04
{
    public static (long, long) Solve(string[] input) => (Part1(input), Part2(input));

    private static int Part1(string[] input) => input.Sum(MinimumInstructionLength);
    private static int Part2(string[] input) => MinimumInstructionLength(string.Join("", input));

    private static int MinimumInstructionLength(string barcode)
    {
        for (var length = 1; length <= barcode.Length; length++)
        {
            var instruction = new string('?', length);
            var success = true;
            for (var i = 0; i < barcode.Length; i++)
            {
                var code = barcode[i];
                var index = i % length;
                if (instruction[index] == '?')
                {
                    if (code != '?') instruction = $"{instruction[..index]}{code}{instruction[(index + 1)..]}";
                }
                else
                {
                    if (code == '?' || instruction[index] == code) continue;
                    success = false;
                    break;
                }
            }
            if (success) return instruction.Length;
        }
        throw new ApplicationException("Fail");
    }
}