namespace CsharpInheritance;

// Modul 6: Shape system — builds the shapes and runs the list operations
public class ShapeSystem
{
    public void Run()
    {
        // Part 2.1 + 2.2: a list of shapes, at least two of each type,
        // all referenced through the abstract base type
        var shapes = new List<Shape>
        {
            new Circle("Circle A", "Red", 3),
            new Circle("Circle B", "Blue", 1.5),
            new Rectangle("Rectangle A", "Green", 4, 2),
            new Rectangle("Rectangle B", "Red", 5, 5),
            new Triangle("Triangle A", "Blue", 6, 3),
            new Triangle("Triangle B", "Green", 4, 7),
        };

        // Part 2.3: print name, color and area for every shape
        Console.WriteLine("--- All shapes ---");
        PrintShapes(shapes);

        // Part 3.1: total area of all shapes
        Console.WriteLine();
        Console.WriteLine($"Total area: {TotalArea(shapes):F2}");

        // Part 3.2: shapes sorted by area, smallest first
        Console.WriteLine();
        Console.WriteLine("--- Sorted by area (low to high) ---");
        PrintShapes(SortedByArea(shapes));

        // Part 3.3: only the shapes of one color
        Console.WriteLine();
        Console.WriteLine("--- Filtered by color: Red ---");
        PrintShapes(FilterByColor(shapes, "Red"));
    }

    private void PrintShapes(List<Shape> shapes)
    {
        foreach (var shape in shapes)
        {
            Console.WriteLine($"{shape.Name} ({shape.Color}): area = {shape.CalculateArea():F2}");
        }
    }

    private double TotalArea(List<Shape> shapes)
    {
        return shapes.Sum(shape => shape.CalculateArea());
    }

    private List<Shape> SortedByArea(List<Shape> shapes)
    {
        return shapes.OrderBy(shape => shape.CalculateArea()).ToList();
    }

    private List<Shape> FilterByColor(List<Shape> shapes, string color)
    {
        return shapes.Where(shape => shape.Color == color).ToList();
    }
}
