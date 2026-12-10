using System;

class Program
{
    static void Main(string[] args)
    {
        Address WatchPartyAddi = new Address ("400 S", "Rexburg", "Idaho", "USA", "840223");
        BaseEvent myEvent = new Lectures("Watch Party", "a Star Wars watch party", "Jan 9th, 2027", "9PM", WatchPartyAddi, "Master Cheif", "100");
        Console.WriteLine(myEvent.StandardDetails());
        Console.WriteLine(myEvent.FullDetails());
        Console.WriteLine(myEvent.ShortDetails()); 
        Console.WriteLine();


        Address ReceptionAddi = new Address ("200 S", "IF", "Idaho", "USA", "84003");
        BaseEvent Reception = new Reception("Wedding", "Seth and Crissy are getting married", "March 30th, 2027", "3PM", ReceptionAddi, "34johnAdler@gmail.com");
        Console.WriteLine(Reception.StandardDetails());
        Console.WriteLine(Reception.FullDetails());
        Console.WriteLine(Reception.ShortDetails());
        Console.WriteLine();

        Address OutdoorAddi = new Address ("2350 S 3000 W", "Provo", "Utah", "USA", "840223");
        BaseEvent OutDoor = new OutdoorGatherings("Camp Fire", "3 large Campfires", "Dec 30th, 2026", "9PM", OutdoorAddi, "Snow");
        Console.WriteLine(OutDoor.StandardDetails());
        Console.WriteLine(OutDoor.FullDetails());
        Console.WriteLine(OutDoor.ShortDetails());
        Console.WriteLine();


    }
}