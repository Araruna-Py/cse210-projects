public class Activity
{
    private string _name;
    private string _description;
    private int _duration;
    public Activity(string name, string description)//, int duration)
    {
        _name = name;
        _description = description;
        //_duration = duration;
    }
    public void DisplayStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine("");
        Console.WriteLine($"{_description}");
        Console.WriteLine("");
    }
    public int SetDuration()
    {
        Console.Write("How long, in seconds, would you like for you session? ");
        string duration = Console.ReadLine();
        _duration = int.Parse(duration);
        return _duration;
    }
    public void DisplayEndingMessage()
    {
        Console.WriteLine("");
        Console.WriteLine("Well done!");
        Console.WriteLine("");
        Console.WriteLine($"you have completed another {_duration} seconds of the {_name}.");
    }
    public void ShowSpinner(int seconds)
    {
        int timer = 0;
        List<string> spinner = new List<string>();
        spinner.Add("-");
        spinner.Add("\\");
        spinner.Add("|");
        spinner.Add("/");
        while (timer <= seconds)
        {
            foreach (string s in spinner)
            {
                Console.Write(s);
                Thread.Sleep(1000);
                Console.Write("\b \b");
                timer++;
            }
        }
        Console.WriteLine("");
    }
    public void ShowCountDown(int second)
    {
        for (int s = second; s > 0; s--)
        {
            Console.Write(s);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
        Console.WriteLine("");
    }
    //public void AShowSpinner(int seconds)
    //{
    //    int times = 4;
    //    int time = 0;
    //    List<string> spinner = new List<string>();
    //    spinner.Add("-");
    //    spinner.Add("\\");
    //    spinner.Add("|");
    //    spinner.Add("/");
    //    while (time != times)
    //    {
    //        foreach (string s in spinner)
    //        {
    //            Console.Write(s);
    //            Thread.Sleep(1000);
    //            Console.Write("\b \b");
    //        }
    //        time++;
    //    }
    //}
}