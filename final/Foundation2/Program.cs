using System;

class Program
{
    static void Main(string[] args)
    {
        Address myAddress = new Address("123 state st", "Rexburg", "ID", "USA");
        Address myAddress2 = new Address("16-16 7th ave", "Vancouver", "British Columbia", "Canada");

        Console.WriteLine(myAddress.getCountry());
        Console.WriteLine(myAddress2.getCountry());
    }
}