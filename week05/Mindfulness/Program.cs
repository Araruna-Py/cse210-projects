using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Mindfulness Project.");
        Console.WriteLine("");
        List<string> mainMenuOptions = new List<string>
        {
            "   1. Start Breathing Activity",
            "   2. Start Listing Activity",
            "   3. Start Reflecting Activity",
            "   4. Quit"
        };
        string userChoice = "";
        bool runProgram = true;
        do
        {
            Console.Clear();
            Console.WriteLine("Menu options:");
            foreach (string option in mainMenuOptions)
            {
                Console.WriteLine(option);
            }
            Console.Write("Select a choice from the menu: ");
            userChoice = Console.ReadLine();
            Console.Clear();
            if (userChoice == "1")
            {
                BreathingActivity breathingActivity = new BreathingActivity("Breathing Activity", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.");
                breathingActivity.DisplayStartingMessage();
                breathingActivity.SetDuration();
                Console.Clear();
                breathingActivity.Run();
                breathingActivity.DisplayEndingMessage();

            }
            else if(userChoice == "4")
            {
                runProgram = false;
            }
        }while(runProgram != false);
    }
}