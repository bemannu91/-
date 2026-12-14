using System;

abstract class Shape
{
    public abstract double GetArea();
}

class Rectangle : Shape
{
    private double width;
    private double height;

    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    public override double GetArea()
    {
        return width * height;
    }
}

class Circle : Shape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

class Program
{
    static void Main()
    {
        Shape rectangle = new Rectangle(4, 5);
        Shape circle = new Circle(3);
        Console.WriteLine(rectangle.GetArea());
        Console.WriteLine(Math.Round(circle.GetArea(), 2));

        Console.ReadKey();
    }
}
