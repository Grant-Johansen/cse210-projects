using System;

class Program
{
    static void Main(string[] args)
    {
    List<Activity> Activities = new List<Activity>();

    Activity Swim = new Swimming(20,20);
    Activity Bike = new Cycling(35, 15);
    Activity Run = new Running(5, 45);

    Activities.Add(Swim);
    Activities.Add(Bike);
    Activities.Add(Run);

    foreach (Activity active in Activities)
    {
        Console.WriteLine(active.GetSummary());
        Console.WriteLine();
    }

    }
}