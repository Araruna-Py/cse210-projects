using System;
// I created one extra option that display the things the user wrote in the second activity.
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
            "   3. Display List (Use this option after doing option 2.)",
            "   4. Start Reflecting Activity",
            "   5. Quit"
        };
        string userChoice = "";
        bool runProgram = true;
        ListingActivity listingActivity = new ListingActivity("Listing Activity", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.");
        List<string> userListInput = listingActivity.GetListFromUser();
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
            else if (userChoice == "2")
            {
                listingActivity.DisplayStartingMessage();
                listingActivity.SetDuration();
                Console.Clear();
                listingActivity.Run();
                listingActivity.DisplayEndingMessage();
            }
            else if (userChoice == "3")
            {

                foreach(string userInput in userListInput)
                {
                    Thread.Sleep(500);
                    Console.WriteLine(userInput);
                    Thread.Sleep(500);
                }
                Thread.Sleep(5000);
                Console.Clear();
            }
            else if (userChoice == "4")
            {
                ReflectingActivity reflectingActivity = new ReflectingActivity("Reflection Activity", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.");
                reflectingActivity.DisplayStartingMessage();
                reflectingActivity.SetDuration();
                Console.Clear();
                reflectingActivity.Run();
                reflectingActivity.DisplayEndingMessage();
            }
            else if(userChoice == "5")
            {
                runProgram = false;
            }
        }while(runProgram != false);
    }
}