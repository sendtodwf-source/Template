using System;

class Program
{
    static void Main(string[] args)
    {
        //These are the addresses for all of the objects
        Address al1 = new Address("1001", "Emmet St.", "Charlottesville", "Virginia", "USA");
        Address ar1 = new Address("1", "800 W University Pkwy", "Orem", "Utah", "USA");
        Address ag1 = new Address("1", "Rondebosch", "Cape Town", "Cape Town", "South Africa");
        //These are the event Objects
        Lecture l1 = new Lecture(150, true,"The Past and Future of Voting Rights", @"Join the Miller Center for a conversation examining the struggle for voting rights and equal participation in American democracy, a central part of Martin Luther King Jr.'s legacy and the Civil Rights Movement.

Drawing on the efforts of King and other civil rights leaders, panelists examine the progress achieved through the Voting Rights Act of 1965, the challenges that remain, and the future of voting access in the United States. They also discuss contemporary debates over the Voting Rights Act, access to the ballot, and the importance of protecting equal political participation in American democracy.", "Thursday, January 21, 2027", 1100, al1, "Elaine Weiss & Kevin K. Gaines (moderator)");
        Reception r1 = new Reception(100, true, "Dance Party", "We like we like to party, we like we like to party", "Friday, January 1st", 0000, ar1, "servicedesk@uvu.edu");
        OutdoorGathering g1 = new OutdoorGathering(0, "Camps Bay Beach", "A popular, white-sand Atlantic beach in Cape Town, South Africa, framed by palm trees and the Twelve Apostles mountain range. It has Blue Flag status, free admission, and a lively promenade lined with restaurants, cafes, and bars right across the road-Google", "Friday, January 1st", 500, ag1, "Nice and Sunny");

        Console.WriteLine("EVENT PLANNER STANDARD DETAILS\n\n");
        Console.WriteLine(l1.StandardDetails());
        Console.WriteLine("\nEVENT PLANNER FULL DETAILS\n\n");
        Console.WriteLine(l1.FullDetails());
        Console.WriteLine("\nEVENT PLANNER SHORT DESCRIPTION\n\n");
        Console.WriteLine(l1.ShortDescription());
        
        Console.WriteLine("EVENT PLANNER STANDARD DETAILS\n\n");
        Console.WriteLine(r1.StandardDetails());
        Console.WriteLine("\nEVENT PLANNER FULL DETAILS\n\n");
        Console.WriteLine(r1.FullDetails());
        Console.WriteLine("\nEVENT PLANNER SHORT DESCRIPTION\n\n");
        Console.WriteLine(r1.ShortDescription());

        Console.WriteLine("EVENT PLANNER STANDARD DETAILS\n\n");
        Console.WriteLine(g1.StandardDetails());
        Console.WriteLine("\nEVENT PLANNER FULL DETAILS\n\n");
        Console.WriteLine(g1.FullDetails());
        Console.WriteLine("\nEVENT PLANNER SHORT DESCRIPTION\n\n");
        Console.WriteLine(g1.ShortDescription());

    }
}