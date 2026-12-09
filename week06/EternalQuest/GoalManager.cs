public class GoalManager
{
    List<Goal> _goals = new List<Goal>();
    private int _score;
    public void Start()
    {
        bool runProgram = true;
        do
        {
            string userChoice = "";
            List<string> menuOptions = new List<string>
            {
                "1. Create a New Goal",
                "2. List Goals",
                "3. Save Goals",
                "4. Load Goals",
                "5. Record Event",
                "6. Quit"
            };
            foreach (string option in menuOptions)
            {
                Console.WriteLine(option);
            }
            Console.Write("Select a choice from the menu: ");
            userChoice = Console.ReadLine();
            Console.WriteLine("");
            if (userChoice == "1")
            {
                CreateGoal();
            }
            else if (userChoice == "6")
            {
                runProgram = false;
            }
        }while(runProgram == true);
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"Your current score is: {_score}!");
    }
    public void ListGoalNames(string goalName)
    {
        
    }
    public void CreateGoal()
    {
        string goalTypeChoice = "";
        List<string> typeOfGoals = new List<string>
            {
                "1. Simple Goal",
                "2. Eternal Goal",
                "3. Checklist Goal"
            };
        Console.WriteLine("The type of Goals are:");
        foreach(string typeGoal in typeOfGoals)
        {
            Console.WriteLine(typeGoal);
        }
        Console.Write("Which type of goal would you like to create? ");
        goalTypeChoice = Console.ReadLine();
        
    }
}