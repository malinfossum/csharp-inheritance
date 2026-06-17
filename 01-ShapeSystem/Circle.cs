namespace CsharpInheritance;

// Modul 6: Shape system — circle, area = π × r²
public class Circle : Shape
{
    public double Radius { get; }

    public Circle(string name, string color, double radius) : base(name, color)
    {
        Radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}
