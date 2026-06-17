using CsharpInheritance;

Run();

void Run()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("=== csharp-inheritance ===");
        Console.WriteLine();
        Console.WriteLine("1 - Shape System");
        Console.WriteLine("2 - Abax Recruitment");
        Console.WriteLine("0 - Exit");
        Console.WriteLine();
        Console.Write("Choose: ");

        var input = Console.ReadLine();
        Console.WriteLine();

        switch (input)
        {
            case "1": new ShapeSystem().Run(); break;
            case "2": new AbaxRecruitment().Run(); break;
            case "0": return;
            default:
                Console.WriteLine("Invalid input.");
                break;
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}
