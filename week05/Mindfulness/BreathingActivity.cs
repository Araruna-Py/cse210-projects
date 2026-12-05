public class BreathingActivity : Activity
{
    //public BreathingActivity(string name, string description, int duration) : base (name, description, duration)
    public BreathingActivity(string name, string description) : base (name, description)
    {
        _name = name;
        _description = description;
    }
    public void Run()
    {
        Console.WriteLine("Get ready...");
        ShowSpinner(5);
        Console.WriteLine("");
        Console.WriteLine("");
        int timer = 0;
        while (timer <= _duration)
        {
            Console.Write("Breath in...");
            ShowCountDown(4);
            Console.WriteLine("");
            Console.Write("Now breath out...");
            ShowCountDown(6);
            Console.WriteLine("");
            timer = timer + 10;
            if(timer >= _duration)
            {
                break;
            }
        }
        Console.WriteLine("");
    }
}