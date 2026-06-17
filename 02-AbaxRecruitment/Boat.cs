namespace CsharpInheritance;

// Modul 6: Abax recruitment — boat
public class Boat : Vehicle
{
    public int TopSpeedKnots { get; }
    public int GrossTonnageKg { get; }

    public Boat(string registrationNumber, int powerKw, int topSpeedKnots, int grossTonnageKg)
        : base(registrationNumber, powerKw)
    {
        TopSpeedKnots = topSpeedKnots;
        GrossTonnageKg = grossTonnageKg;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"  Boat: top speed {TopSpeedKnots} knots, {GrossTonnageKg} kg gross tonnage");
    }
}
