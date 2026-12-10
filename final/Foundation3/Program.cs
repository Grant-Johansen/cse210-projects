using System;

class Program
{
    static void Main(string[] args)
    {
        Address WatchPartyAddi = new Address ("400 S", "Rexburg", "Idaho", "USA", "840223");
        BaseEvent myEvent = new Lectures("Watch Party", "a Star Wars watch party", "Jan 9th, 2027", "9PM", WatchPartyAddi, "Master Cheif", "100");
        Console.WriteLine(myEvent.StandardDetails());
        Console.WriteLine(myEvent.FullDetails());

    }
}