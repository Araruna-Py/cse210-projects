public class GoalManager
{
    List<Goal> _goals = new List<Goal>();
    private int _score = 0;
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
                Console.WriteLine("");
            }
            else if (userChoice == "2")
            {
                ListGoalDetails();
                Console.WriteLine("");
            }
            else if (userChoice == "5")
            {
                RecordEvent();
                Console.WriteLine("");
            }
            else if (userChoice == "6")
            {
                runProgram = false;
                Thread.Sleep(3000);
                Console.Clear();
            }
        }while(runProgram == true);
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"Your current score is: {_score}!");
    }
    public void ListGoalNames()
    {
        int number = 0;
        Console.WriteLine("The goals are:");
        foreach (Goal goal in _goals)
        {
            number++;
            Console.WriteLine($"{number}. {goal.GetShortName()}");
        }
    }
    public void ListGoalDetails()
    {
        int number = 0;
        foreach (Goal goal in _goals)
        {
            number++;
            Console.WriteLine($"{number}. {goal.GetDetailsString()}");
        }
    }
    public void CreateGoal()
    {
        string goalTypeChoice = "";
        string goalName = "";
        string goalDescription = "";
        string goalPoints = "";
        int intGoalPoints = 0;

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
        Console.Write("What is the name of your goal? ");
        goalName = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        goalDescription = Console.ReadLine();
        Console.Write("What is ther amount of points associated with this goal? ");
        goalPoints = Console.ReadLine();
        intGoalPoints = int.Parse(goalPoints);
        if (goalTypeChoice == "1")
        {
            SimpleGoal simpleGoal = new SimpleGoal(goalName, goalDescription, intGoalPoints);
            _goals.Add(simpleGoal);
        }
    }
    public void RecordEvent()
    {
        string userChoice = "";
        int goalListIndex;
        ListGoalNames();
        Console.WriteLine("Which goal did you accomplish? ");
        userChoice = Console.ReadLine();
        goalListIndex = int.Parse(userChoice);
        goalListIndex = goalListIndex -1;
        Goal goalOption = _goals[goalListIndex];
        goalOption.RecordEvent();
        _score = _score + goalOption.GetPoints();
        Console.WriteLine($"Congratulations! You earned {goalOption.GetPoints()}!");
        Console.WriteLine($"You now have {_score} points.");
    }
}