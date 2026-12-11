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
    public SimpleGoal(string name, string description, int points, bool isComplete) : base (name, description, points)
    {
        _shortName = name;
        _description = description;
        _points = points;
        if (isComplete == true)
        {
            _isComplete = isComplete;
        }
        else if (isComplete == false)
        {
            _isComplete = isComplete;
        }
    }
    public override int RecordEvent()
    {
        _isComplete = true;
        return _points;
    }
    public override bool IsComplete()
    {
        return _isComplete;
    }
    public override string GetStringRepresentation()
    {
        //string representation = "";
        //representation = $"SimpleGoal:{_shortName},{_description},{_points},{_isComplete}";
        //return representation;
        return $"SimpleGoal:{_shortName},{_description},{_points},{_isComplete}";
    }
}