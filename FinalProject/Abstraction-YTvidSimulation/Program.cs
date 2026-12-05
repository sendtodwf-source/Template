using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> myFeed = new List<Video>(); // The list of videos that we will itterate through

        Comment comment11 = new Comment("John", "Wow this is so funny hahahah");
        Comment comment12 = new Comment("Sarah", "You're so goofy!");
        Comment comment13 = new Comment("Karen", "People these days");

        List<Comment> comments1 = new List<Comment>();
        comments1.Add(comment11);
        comments1.Add(comment12);
        comments1.Add(comment13);
        Video Vid1 = new Video("My First Video", "Griffen Jordan", 6390, comments1);
        myFeed.Add(Vid1);

        Comment comment21 = new Comment("bob marley", "nice man");
        Comment comment22 = new Comment("Fineas", "You did it so well!");
        Comment comment23 = new Comment("Micheal Jackson", "Woww!");

        List<Comment> comments2 = new List<Comment>();
        comments2.Add(comment21);
        comments2.Add(comment22);
        comments2.Add(comment23);
        Video Vid2 = new Video("Check out my new song!!", "Suzan the Rockstar", 1203, comments2);
        myFeed.Add(Vid2);

        Comment comment31 = new Comment("Reggy", "SO IT'S TRUE! I KNEW THAT FELINES WOULD TAKE OVER THE JOB MARKET!");
        Comment comment32 = new Comment("Sarah", "Unbelievably tired of these videos :{ }");
        Comment comment33 = new Comment("Karen", "There will be a day when you will be sitting on your desk\nand one will just pop out thier laptop and\nproceed to take away your job!");

        List<Comment> comments3 = new List<Comment>();
        comments3.Add(comment31);
        comments3.Add(comment32);
        comments3.Add(comment33);
        Video Vid3 = new Video("Why this kitten will take over your job!", "Bob Mills", 4056, comments3);
        myFeed.Add(Vid3);

        foreach (Video curVid in myFeed)
        {
        Console.WriteLine(curVid.GetFullVid());
        Console.WriteLine(curVid.GetCommentsSection());
        }
    }
}