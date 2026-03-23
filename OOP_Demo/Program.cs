using System;

// Abstract class
public abstract class Shape
{
    private string color;

    // Property (Encapsulation)
    public string Color
    {
        get { return color; }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                color = value;
            }
        }
    }

    // Constructor
    public Shape(string color)
    {
        Color = color;
    }

    // Abstract method
    public abstract double Area();

    // Regular method
    public void DisplayColor()
    {
        Console.WriteLine($"Shape Color: {Color}");
    }
}

// Inheritance
public class Circle : Shape
{
    private double radius;

    public Circle(string color, double radius) : base(color)
    {
        this.radius = radius;
    }

    // Polymorphism (Method Overriding)
    public override double Area()
    {
        return Math.PI * radius * radius;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        // Runtime Polymorphism
        Shape circle = new Circle("Red", 5);

        circle.DisplayColor();
        Console.WriteLine($"Area of the circle: {circle.Area()}");
    }
}