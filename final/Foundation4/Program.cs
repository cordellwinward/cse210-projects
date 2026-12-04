using System;
using System.Buffers.Text;

class Program
{
    static void Main(string[] args)
    {

        List<BaseActivity> exercises = [
            new RunningActivity(new DateOnly(2026, 10, 12), 30, 7.24),
            new CyclingActivity(new DateOnly(2026, 11, 22), 90, 26.3),
            new SwimmingActivity(new DateOnly(2026, 12, 1), 20, 18)
        ];

        foreach (BaseActivity e in exercises)
        {
            Console.WriteLine(e.CreateSummary());
        }
    }
}