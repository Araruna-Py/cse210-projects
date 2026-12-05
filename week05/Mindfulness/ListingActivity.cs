public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts = new List<string>();
    public ListingActivity(string name, string description) : base(name, description)
    {
        name = "Listing Activity";
        description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";
    }
    public void Run()
    {
        
    }
    public void GetRandomPrompt()
    {
        
    }
    public List<string> GetListFromUser()
    {
        return _prompts;
    }
}