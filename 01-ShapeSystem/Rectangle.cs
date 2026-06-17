namespace CsharpInheritance;

// Modul 6: Shape system — rectangle, area = length × width
public class Rectangle : Shape
{
    public double Length { get; }
    public double Width { get; }

    public Rectangle(string name, string color, double length, double width) : base(name, color)
    {
        Length = length;
        Width = width;
    }

    public override double CalculateArea()
    {
        return Length * Width;
    }
}
