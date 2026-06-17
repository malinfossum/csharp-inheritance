namespace CsharpInheritance;

// Modul 6: Abax recruitment — airplane that can fly
public class Airplane : Vehicle
{
    public int WingspanMeters { get; }
    public int CargoCapacityTons { get; }
    public int EmptyWeightTons { get; }
    public string PlaneClass { get; }

    public Airplane(string registrationNumber, int powerKw, int wingspanMeters, int cargoCapacityTons, int emptyWeightTons, string planeClass)
        : base(registrationNumber, powerKw)
    {
        WingspanMeters = wingspanMeters;
        CargoCapacityTons = cargoCapacityTons;
        EmptyWeightTons = emptyWeightTons;
        PlaneClass = planeClass;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"  Airplane: {WingspanMeters} m wingspan, {CargoCapacityTons} t cargo, {EmptyWeightTons} t empty weight, {PlaneClass}");
    }

    public void Fly()
    {
        Console.WriteLine($"{RegistrationNumber} is flying.");
    }
}
