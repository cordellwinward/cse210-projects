using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        videos.Add(new Video("Cooking With Josh", "Joshes Cooking", 90));
        videos[0].AddComment("Kara", "That looks really good");
        videos[0].AddComment("Peter", "I want to try that!!");
        videos[0].AddComment("Ashlyn", "I just made that! It was so good!");

        List<Comment> Video1Comments = [
            new Comment("Steve", "This was so helpful!!!"),
            new Comment("Mary", "Your video needs to explain things clearer"),
            new Comment("James", "Hey, I know the guy that made this video!")
        ];
        videos.Add(new Video("Calculus Help", "James Cook", 1000, Video1Comments));


        List<Comment> Video2Comments = [
            new Comment("Seth", "I loved learning how you fish!!"),
            new Comment("Fabian", "I can't believe that you posted a 20 minute video and you didn't even catch anything!"),
            new Comment("Addie", "This was cool!"),
            new Comment("Kate", "Thanks for sharing your tips!")
        ];
        videos.Add(new Video("Fishing 101", "Jackson7", 2000, Video2Comments));

        foreach (Video v in videos)
        {
            Console.WriteLine(v.FormatVideoInformation());
        }
        // Console.WriteLine(videos[2].FormatVideoInformation());
    }
}