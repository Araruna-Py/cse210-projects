public class ListingActivity : Activity
{
    private int _count;
    private List<string> _userInputsList = new List<string>();
    private List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };
    public ListingActivity(string name, string description) : base(name, description)
    {
        _name = name;
        _description = description;
    }
    public void Run()
    {
        _count = 0;
        string userInput = "";
        List<string> userInputList = GetListFromUser();
        bool runWhile = true;
        Console.WriteLine("Get ready...");
        ShowSpinner(5);
        Console.WriteLine("");
        Console.WriteLine("List as many responses you can to the following prompt:");
        GetRandomPrompt();
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        DateTime startTime = DateTime.Now;
        DateTime futureTime = startTime.AddSeconds(_duration);
        while(runWhile == true)
        {
            Console.Write("> ");
            userInput = Console.ReadLine();
            userInputList.Add(userInput);
            DateTime currentTime = DateTime.Now;
            _count++;
            if(currentTime >= futureTime)
            {
                runWhile = false;
            }
        }
        Console.WriteLine($"You listed {_count} items!");
    }
    public void GetRandomPrompt()
    {
        Random randomPromptIndex = new Random();
        int index = randomPromptIndex.Next(0,_prompts.Count);
        Console.WriteLine($"  --- {_prompts[index]} ---  ");
    }
    public List<string> GetListFromUser()
    {
        return _userInputsList;
    }
}