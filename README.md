# C# Inheritance

Modul 6 of Emne 3 at Get Academy — inheritance. A shared base class captures what a family of types has in common, and each subclass inherits from it and adds or overrides what makes it specific, so different types can be treated the same through the base type.

Single console project with a menu — each task is its own entry class. Run the app, pick a number, see the exercise output.

Each task lives in its own numbered folder; all classes share the flat `CsharpInheritance` namespace.

## Tasks

| # | Entry class | Curriculum (NO) | What |
|---|---|---|---|
| 1 | `ShapeSystem` | Formkontrollsystem | An abstract `Shape` (`Name`, `Color`, abstract `CalculateArea`) with `Circle`, `Rectangle` and `Triangle` subclasses. A `List<Shape>` holds them all, then computes total area, sorts by area and filters by color through the shared base type. |
| 2 | `AbaxRecruitment` | Abaxrekruttering | A `Vehicle` base (`RegistrationNumber`, `PowerKw`, `PrintInfo`, `IsSameVehicleAs`) with `Car`, `Airplane` and `Boat` subclasses that add their own fields and behaviour (`Drive`, `Fly`). Models a domain with inheritance — shared state in the base, type-specific data and actions in the subclasses. |

## Run

```powershell
dotnet run
```
