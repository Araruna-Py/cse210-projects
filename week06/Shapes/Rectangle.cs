public class Rectangle : Shape
{
    private double _length;
    private double _width;
    public Rectangle(string color, string shapeName, double length, double width) : base(color, shapeName)
    {
        _shapeName = shapeName;
        _color = color;
        _length = length;
        _width = width;
    }
    public override double GetArea()
    {
        double area = _length * _width;
        return area;
    }
}