namespace CsharpInheritance;

// Modul 6: Abax recruitment — car, a light vehicle that can drive
public class Car : Vehicle
{
    public int TopSpeedKmh { get; }
    public string Color { get; }
    public string VehicleType { get; }

    public Car(string registrationNumber, int powerKw, int topSpeedKmh, string color, string vehicleType)
        : base(registrationNumber, powerKw)
    {
        TopSpeedKmh = topSpeedKmh;
        Color = color;
        VehicleType = vehicleType;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"  Car: top speed {TopSpeedKmh} km/h, {Color}, {VehicleType}");
    }

    public void Drive()
    {
        Console.WriteLine($"{RegistrationNumber} is driving.");
    }
}
