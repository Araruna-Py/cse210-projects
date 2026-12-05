public class ReflectingActivity : Activity
{
    public List<string> _prompts = new List<string>();
    public List<string> _questions = new List<string>();
    public ReflectingActivity(string name, string description) : base(name, description)
    {
        name = "Reflection Activity";
        description = "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.";
    }
    public void Run()
    {
        
    }
    public string GetRandomPrompt()
    {
        string prompt = "";
        return prompt;
    }
    public string GetRandomQuestion()
    {
        string question = "";
        return question;
    }
    public void DisplayPrompt()
    {
        
    }
    public void DisplayQuestions()
    {
        
    }
}