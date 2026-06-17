namespace CsharpInheritance;

// Modul 6: Shape system — triangle, area = base × height ÷ 2
public class Triangle : Shape
{
    // 'Base' is a valid identifier — the C# keyword is the lowercase 'base'
    public double Base { get; }
    public double Height { get; }

    public Triangle(string name, string color, double baseLength, double height) : base(name, color)
    {
        Base = baseLength;
        Height = height;
    }

    public override double CalculateArea()
    {
        return Base * Height / 2;
    }
}
