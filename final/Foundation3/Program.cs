using System;
using System.Diagnostics.Tracing;

class Program
{
    static void Main(string[] args)
    {
        List<Event> events = [
            
            new LectureEvent("Forum", "A forum on the use of ladders in roofing", new DateOnly(2027, 2, 17), 
                    new TimeOnly(13, 30),  new Address("123 Main St", "Rexburg", "ID"), "George Stuart", 2000),
            new ReceptionEvent("Wedding Reception", "A wedding reception for Emma and James", new DateOnly(2027, 6, 10),
                    new TimeOnly(18, 00),  new Address("1221 17th ST", "Idaho Falls", "ID"), "emmajames@example.com"),
            new OutdoorEvent("Christmas Party", "A big outdoor Christmas Party", 
                    new DateOnly(2026, 12, 19), new TimeOnly(18, 00), new Address("14 Center Plaza", "Salt Lake City", "UT"),
                    "The weather is expected to be 22 degrees and snowing.")
        ];

        foreach (Event e in events)
        {
            Console.WriteLine(
                $"""
                Standard Details
                {e.GenerateStandardDetails()}

                Full Details
                {e.GenerateFullDetails()}

                Short Description
                {e.GenerateShortDescription()}


                """
            );
        }
    }
}