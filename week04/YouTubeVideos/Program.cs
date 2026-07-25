using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // --- Video 1 ---
        Video video1 = new Video("How to Bake Sourdough Bread", "Baker Bea", 720);
        video1.AddComment(new Comment("Jordan", "This recipe finally worked for me, thank you!"));
        video1.AddComment(new Comment("Priya", "Can I use whole wheat flour instead?"));
        video1.AddComment(new Comment("Sam", "The crust looks amazing."));
        video1.AddComment(new Comment("Alexis", "How long did you let it proof?"));
        videos.Add(video1);

        // --- Video 2 ---
        Video video2 = new Video("Learn C# in 30 Minutes", "Code with Chris", 1800);
        video2.AddComment(new Comment("Marcus", "Great explanation of classes and objects."));
        video2.AddComment(new Comment("Wei", "Could you do a video on interfaces next?"));
        video2.AddComment(new Comment("Fatima", "This helped me understand encapsulation."));
        videos.Add(video2);

        // --- Video 3 ---
        Video video3 = new Video("Top 10 Hiking Trails in Idaho", "Trail Tales", 950);
        video3.AddComment(new Comment("Derek", "Adding these to my bucket list."));
        video3.AddComment(new Comment("Lily", "Is the third trail dog-friendly?"));
        video3.AddComment(new Comment("Owen", "Great views in this video!"));
        video3.AddComment(new Comment("Nina", "What time of year did you film this?"));
        videos.Add(video3);

        // --- Video 4 ---
        Video video4 = new Video("Building a Budget in 10 Steps", "Money Mindset", 630);
        video4.AddComment(new Comment("Carlos", "Step 4 changed how I track expenses."));
        video4.AddComment(new Comment("Hana", "Do you have a template for this?"));
        video4.AddComment(new Comment("Trevor", "Simple and easy to follow, thanks!"));
        videos.Add(video4);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.Title}");
            Console.WriteLine($"Author: {video.Author}");
            Console.WriteLine($"Length: {video.LengthInSeconds} seconds");
            Console.WriteLine($"Number of Comments: {video.GetNumberOfComments()}");
            Console.WriteLine("Comments:");

            foreach (Comment comment in video.Comments)
            {
                Console.WriteLine($"  - {comment.CommenterName}: {comment.Text}");
            }

            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine();
        }
    }
}