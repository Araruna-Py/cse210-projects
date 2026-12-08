public class Circle : Shape
{
    private double _radius;
    public Circle(string color, string shapeName, double radius) : base(color, shapeName)
    {
        _shapeName = shapeName;
        _color = color;
        _radius = radius;
    }
    public override double GetArea()
    {
        double totalRadius = _radius * _radius;
        double area = totalRadius * 3.14;
        return area;
    }
}