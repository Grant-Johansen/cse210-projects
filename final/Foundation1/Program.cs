using System;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("GIVING A MANSION AWAY TO A HOMELESS PERSON!!!","MR.BEAST","45:32");
        Comment v1Comm1 = new Comment("JessCapped2", "First");
        video1.AddComments(v1Comm1);
    }
}