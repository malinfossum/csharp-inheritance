namespace CsharpInheritance;

// Modul 6: Abax recruitment — abstract base class shared by every vehicle
public abstract class Vehicle
{
    public string RegistrationNumber { get; }
    public int PowerKw { get; }

    protected Vehicle(string registrationNumber, int powerKw)
    {
        RegistrationNumber = registrationNumber;
        PowerKw = powerKw;
    }

    // Common line every vehicle prints; subclasses call base.PrintInfo() then add their own
    public virtual void PrintInfo()
    {
        Console.WriteLine($"{RegistrationNumber} — {PowerKw} kW");
    }

    // Two vehicles are the same if they share a registration number
    public bool IsSameVehicleAs(Vehicle other)
    {
        return RegistrationNumber == other.RegistrationNumber;
    }
}
