using System.IO.Enumeration;
using System.IO;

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
            DisplayPlayerInfo();
            List<string> menuOptions = new List<string>
            {
                "1. Create a New Goal",
                "2. List Goals",
                "3. Save Goals",
                "4. Load Goals",
                "5. Record Event",
                "6. Remove Goal",
                "7. Quit"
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
            else if (userChoice == "3")
            {
                SaveGoals();
                Console.WriteLine("");
            }
            else if (userChoice == "4")
            {
                LoadGoals();
                Console.WriteLine("");
            }
            else if (userChoice == "5")
            {
                RecordEvent();
                Console.WriteLine("");
            }
            else if (userChoice == "6")
            {
                RemoveGoal();
                Console.WriteLine("");
            }
            else if (userChoice == "7")
            {
                runProgram = false;
                Thread.Sleep(3000);
                Console.Clear();
            }
        }while(runProgram == true);
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine("");
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine("");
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
        string strGoalTarget = "";
        int intGoalTarget = 0;
        string strGoalBonus = "";
        int intGoalBonus = 0;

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
        else if (goalTypeChoice == "2")
        {
            EternalGoal eternalGoal = new EternalGoal(goalName, goalDescription, intGoalPoints);
            _goals.Add(eternalGoal);
        }
        else if (goalTypeChoice == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            strGoalTarget = Console.ReadLine();
            intGoalTarget = int.Parse(strGoalTarget);
            Console.Write("What is the bonus for accomplishing it that many times? ");
            strGoalBonus = Console.ReadLine();
            intGoalBonus = int.Parse(strGoalBonus);
            ChecklistGoal checklistGoal = new ChecklistGoal(goalName, goalDescription, intGoalPoints, intGoalBonus, intGoalTarget);
            _goals.Add(checklistGoal);
        }
        else
        {
            Console.WriteLine("Invalid option");
        }
    }
    public void RecordEvent()
    {
        string userChoice = "";
        int goalListIndex;
        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        userChoice = Console.ReadLine();
        goalListIndex = int.Parse(userChoice);
        goalListIndex = goalListIndex -1;
        Goal goalOption = _goals[goalListIndex];
        goalOption.RecordEvent();
        _score = _score + goalOption.GetPoints();
        Console.WriteLine($"Congratulations! You earned {goalOption.GetPoints()}!");
        Console.WriteLine($"You now have {_score} points.");
    }
    public void SaveGoals()
    {
        string filename;
        Console.Write("What is the filename for the goal file? ");
        filename = Console.ReadLine();
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach(Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
    }
    public void LoadGoals()
    {
        string filename;
        Console.Write("What is the filename for the goal file? ");
        filename = Console.ReadLine();
        string[] lines = System.IO.File.ReadAllLines(filename);
        string score = lines[0];
        _score = int.Parse(score);
        bool booleanValue = false;
        for (int l = 1; l < lines.Count(); l++)
        {
            string[] parts = lines[l].Split(",");
            // Split and see the type of goal
            string category = parts[0];
            string[] types = category.Split(":");
            string typeGoal = types[0];
            string goalName = types[1];
            // Split to see the description and the points
            string description = parts[1];
            string sPoints = parts[2];
            int points = int.Parse(sPoints);
            if (typeGoal == "SimpleGoal")
            {
                string sBoolean = parts[3];
                if (sBoolean == "True")
                {
                    booleanValue = true;
                }
                else
                {
                    booleanValue = false;
                }
                SimpleGoal simpleGoal = new SimpleGoal(goalName, description, points, booleanValue);
                _goals.Add(simpleGoal);
                Console.WriteLine("Goals loaded.");
            }
            else if (typeGoal == "EternalGoal")
            {
                EternalGoal eternalGoal = new EternalGoal(goalName, description, points);
                _goals.Add(eternalGoal);
                Console.WriteLine("Goals loaded.");
            }
            else if (typeGoal == "ChecklistGoal")
            {
                string sBonus = parts[3];
                int bonus = int.Parse(sBonus);
                string sTarget = parts[4];
                int target = int.Parse(sTarget);
                string sAmountCompleted = parts[5];
                int amountCompleted = int.Parse(sAmountCompleted);
                ChecklistGoal checklistGoal = new ChecklistGoal(goalName, description, points, bonus, target, amountCompleted);
                _goals.Add(checklistGoal);
                Console.WriteLine("Goals loaded.");
            }
        }
        
    }
    public void RemoveGoal()
    {
        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{goal.GetDetailsString()}");
        }
        Console.WriteLine("");
        Console.Write("What goal would you like to remove? ");
        string goalIndex = Console.ReadLine();
        int index = int.Parse(goalIndex);
        index = index - 1;
        if (index >= 0)
        {
            if (index < _goals.Count)
            {
                _goals.RemoveAt(index);
            }
        }
    }
}