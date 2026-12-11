using System;
// I created one extra option that the user can remove any goal he or she want it.
// To do that, I use this website to learn: https://www.w3schools.com/cs/cs_list.php
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the EternalQuest Project.");
        Console.WriteLine("");
        GoalManager goalManager = new GoalManager();
        goalManager.Start();
    }
}