using System;

class Program
{
    static void Main(string[] args)
    {
        RunningActivity run = new RunningActivity(new DateOnly(2026, 10, 12), 30, 7.24);

        Console.WriteLine(run.CreateSummary());
    }
}