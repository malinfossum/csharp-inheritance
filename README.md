# C# Inheritance

Modul 6 of Emne 3 at Get Academy — inheritance. A shared abstract base class defines what every shape has in common, and each concrete shape inherits from it and provides its own area calculation, so different types can be treated the same through the base type.

Single console project with a menu — each task is its own entry class. Run the app, pick a number, see the exercise output.

Each task lives in its own numbered folder; all classes share the flat `CsharpInheritance` namespace.

## Tasks

| # | Entry class | Curriculum (NO) | What |
|---|---|---|---|
| 1 | `ShapeSystem` | Formkontrollsystem | An abstract `Shape` (`Name`, `Color`, abstract `CalculateArea`) with `Circle`, `Rectangle` and `Triangle` subclasses. A `List<Shape>` holds them all, then computes total area, sorts by area and filters by color through the shared base type. |

## Run

```powershell
dotnet run
```
