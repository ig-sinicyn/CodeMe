using System.Diagnostics;

namespace CodeMe.Basics.CommandLine;

internal class Program
{
    private static void Main(string[] args)
    {
        var sw = Stopwatch.StartNew();
        Console.WriteLine("Hello, World!");
        Console.WriteLine(sw.Elapsed);
    }
}