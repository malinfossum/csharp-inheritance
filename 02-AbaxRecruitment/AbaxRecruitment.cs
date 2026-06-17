namespace CsharpInheritance;

// Modul 6: Abax recruitment — builds the vehicles and runs the scenario
public class AbaxRecruitment
{
    public void Run()
    {
        var car1 = new Car("NF123456", 147, 200, "Green", "Light vehicle");
        var car2 = new Car("NF654321", 150, 195, "Blue", "Light vehicle");

        Console.WriteLine("--- Car 1 ---");
        car1.PrintInfo();

        Console.WriteLine();
        Console.WriteLine("--- Car 2 ---");
        car2.PrintInfo();

        // Are the two cars the same vehicle?
        Console.WriteLine();
        Console.WriteLine($"Car 1 and Car 2 the same vehicle? {(car1.IsSameVehicleAs(car2) ? "Yes" : "No")}");

        var airplane = new Airplane("LN1234", 1000, 30, 2, 10, "Jet plane");
        Console.WriteLine();
        Console.WriteLine("--- Airplane ---");
        airplane.PrintInfo();

        // Ask the airplane to fly and car 1 to drive
        Console.WriteLine();
        airplane.Fly();
        car1.Drive();

        var boat = new Boat("ABC123", 100, 30, 500);
        Console.WriteLine();
        Console.WriteLine("--- Boat ---");
        boat.PrintInfo();
    }
}
