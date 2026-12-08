public abstract class Shape
{
    protected string _color;
    protected string _shapeName;
    public Shape(string color, string shapeName)
    {
        _shapeName = shapeName;
        _color = color;
    }
    public void SetShapeName(string shapeName)
    {
        _shapeName = shapeName;
    }
    public string GetShapeName()
    {
        return _shapeName;
    }
    public void SetColor(string color)
    {
        _color = color;
    }
    public string GetColor()
    {
        return _color;
    }
    public abstract double GetArea();
}