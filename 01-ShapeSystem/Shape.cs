namespace CsharpInheritance;

// Modul 6: Shape system — abstract base class shared by every shape
public abstract class Shape
{
    public string Name { get; }
    public string Color { get; }

    protected Shape(string name, string color)
    {
        Name = name;
        Color = color;
    }

    public abstract double CalculateArea();
}
