using System;

class Program
{
    static void Main(string[] args)
    {
        //Instantiate List object
        List<Activity> activities = new List<Activity>();
        //Instantiate Activites
        Activity a1 = new Activity(30, 3);
        Activity a2 = new Running(30, 3);
        Activity a3 = new Swimming(30, 50);
        Activity a4 = new Cycling(6, 1);
        //Append objects to List index
        activities.Add(a1);
        activities.Add(a2);
        activities.Add(a3);
        activities.Add(a4);
        //Itterate Through List of content
        foreach (Activity a in activities)
        {
            Console.WriteLine($"{a.GetSummary()}\n");
        }
    }
}
