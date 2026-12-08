using System.IO.Compression;

public abstract class Goal
{
    protected string _shortName;
    protected string _description;
    protected int _points;
    public abstract void RecordEvent();
    public abstract bool IsComplete();
    public virtual string GetDetailsString()
    {
        string details = "";
        return details;
    }
    public abstract string GetStringRepresentation();
}