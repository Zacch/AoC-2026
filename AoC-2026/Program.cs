
using System.Diagnostics;
using AoC_2026.Problems;

var stopwatch = new Stopwatch();
stopwatch.Start();
var input = File.ReadAllLines("Day04.txt");
Console.WriteLine($"Solution: {Day04.Solve(input)}");
stopwatch.Stop();
Console.WriteLine($"Time elapsed: {stopwatch.ElapsedMilliseconds} ms");