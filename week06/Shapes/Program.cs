using System;
using System.Reflection.Metadata;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("Hello World! This is the Shapes Project.");
        Console.WriteLine("");
        List<Shape> shapes = new List<Shape>();
        Square square = new Square("Blue", "Square", 4);
        shapes.Add(square);
        //square.SetColor("Blue");
        //Console.WriteLine($"The square is {square.GetColor()}, and the area is {square.GetArea()}");
        Rectangle rectangle = new Rectangle("Red", "Rectangle", 10, 5);
        shapes.Add(rectangle);
        //rectangle.SetColor("Red");
        //Console.WriteLine($"The rectangle is {rectangle.GetColor()}, and the area is {rectangle.GetArea()}");
        Circle circle = new Circle("White", "Circle", 3);
        shapes.Add(circle);
        //circle.SetColor("White");
        //Console.WriteLine($"The circle is {circle.GetColor()}, and the area is {circle.GetArea()}");
        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"The {shape.GetShapeName()} color is {shape.GetColor()}, and the area is {shape.GetArea()}");
        }

    }
}