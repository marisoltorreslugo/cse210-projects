using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine();
        List<Video> videos = new List<Video>();

        Video v1 = new Video();
        v1._title = "C# Course From Scratch: First Steps in One Hour";
        v1._author = "Brais Moure";
        v1._length = 3600;
        v1._comments.Add(new Comment
        {
            _name = "Sebastian",
            _text = "I really love these sections; they are a simple way to learn a programming language—starting with a 'Hello, World!' —and help you decide whether or not to continue with that language."
        });
        v1._comments.Add(new Comment
        {
            _name = "Miranda",
            _text = "I love your work, Brais! You’ve covered everything I was looking for! Thanks a million for so much high-quality content."
        });
        v1._comments.Add(new Comment
        {
            _name = "Frank",
            _text = "I need help; I’m having trouble printing the letter 'ñ' and accented vowels in C# and C++. Could someone please help me?"
        });
        videos.Add(v1);

        Video v2 = new Video();
        v2._title = "Create your first AI AGENT in 15 minutes";
        v2._author = "Xavier Mitjana";
        v2._length = 1020;
        v2._comments.Add(new Comment
        {
            _name = "Peter",
            _text = "Best of all, you can learn to create your own AI agent without knowing how to program."
        });
        v2._comments.Add(new Comment
        {
            _name = "Katia",
            _text = "I was looking for information about AI agents, and this is the best video I’ve seen so far. You explain everything very clearly, briefly, and concisely, step by step. Very well explained—congratulations, and thank you so much!!!"
        });
        v2._comments.Add(new Comment
        {
            _name = "Samuel",
            _text = "Excellent video. Reading the comments, I see that for Gemini, it’s done via Antigravity. I thought Antigravity was only for building applications!"
        });
        videos.Add(v2);

        Video v3 = new Video();
        v3._title = "The Ultimate Beginner's Guide to Claude AI";
        v3._author = "Metics Media";
        v3._length = 6480;
        v3._comments.Add(new Comment
        {
            _name = "Steven",
            _text = "The way you present is underrated This deserves recognition."
        });
        v3._comments.Add(new Comment
        {
            _name = "Matteo",
            _text = "One of the most complete and clearest videos ever about this magnificent tool."
        });
        v3._comments.Add(new Comment
        {
            _name = "Ramlath",
            _text = "Another reason to stay up past bedtime."
        });
        videos.Add(v3);

        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine();
        }

    }
}