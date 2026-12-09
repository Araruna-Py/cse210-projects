using System.Drawing;

public class SimpleGoal : Goal
{
    private bool _isComplete;
    public SimpleGoal(string name, string description, int points) : base (name, description, points)
    {
        _shortName = name;
        _description = description;
        _points = points;
        _isComplete = false;
    }
    public override void RecordEvent()
    {
        
    }
    public override bool IsComplete()
    {
        return _isComplete = true;
    }
    public override string GetStringRepresentation()
    {
        string representation = "";
        representation = $"SimpleGoal:{_shortName},{_description},{_points},{_isComplete}";
        return representation;
    }
}