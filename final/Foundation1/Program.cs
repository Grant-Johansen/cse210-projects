using System;

class Program
{
    static void Main(string[] args)
    {
        List <Video> Videos = new List<Video>();
        Video video1 = new Video("GIVING A MANSION AWAY TO A HOMELESS PERSON!!!","MR.BEAST","45:32");
        Comment v1Comm1 = new Comment("JessCapped2", "First");
        Comment v1Comm2 = new Comment("HarryTillsDirt", "Like this comment so I can come back here plz");
        Comment v1Comm3 = new Comment("HillaryJimson", "This is AI for sure");
        Videos.Add(video1);
        video1.AddComments(v1Comm1);
        video1.AddComments(v1Comm2);
        video1.AddComments(v1Comm3);

        Video video2 = new Video("Counting to 5","Ms.Pacafist","0:45");
        Comment v2Comm1 = new Comment("117Cheif", "45 seconds I'll never get back...");
        Comment v2Comm2 = new Comment("HarryTillsDirt", "Second");
        Comment v2Comm3 = new Comment("HillaryJimson", "Anthoer day, another AI slop");
        Videos.Add(video2);
        video2.AddComments(v2Comm1);
        video2.AddComments(v2Comm2);
        video2.AddComments(v2Comm3);

        Video video3 = new Video("Minecraft Music for sleep","Ms.Pacafist","1:10:35");
        Comment v3Comm1 = new Comment("UTES4Lif$", "This gives me so much nastolgia");
        Comment v3Comm2 = new Comment("RUNNNNINit", "This was my childhood");
        Comment v3Comm3 = new Comment("Wally Wonka", "First peaceful sleep I've had in years");
        Videos.Add(video3);
        video3.AddComments(v3Comm1);
        video3.AddComments(v3Comm2);
        video3.AddComments(v3Comm3);


        foreach (Video video in Videos)
        {
        Console.WriteLine(video.FormatedVideo());
        video.DisplayComments();
        Console.WriteLine();
        }
        

    }
}