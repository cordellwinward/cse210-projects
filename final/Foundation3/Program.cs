using System;

class Program
{
    static void Main(string[] args)
    {
        Event event1 = new Event("Fishing", "A fishing trip to the lake", new DateOnly(2027, 2, 17), 
                                new TimeOnly(13, 30),  "123 Main St, Rexburg, ID", "Sample");

        Console.WriteLine(event1.GenerateStandardDetails());
        Console.WriteLine(event1.GenerateShortDescription());
    }
}