# Learning Platform - LINQ

C# console project with User, Student, Lecturer and Course classes, 15 fictional users and 6 courses.

Demonstrates GroupBy, Join, OrderByDescending, SelectMany, Distinct, Intersect, Skip, Take, ToDictionary, All, Any and bonus GroupJoin.

Age 40 is included in the 18-40 group; the final group is over 40. One lecturer intentionally has no courses, so the All check returns false and GroupJoin displays a zero count. All queries execute automatically when the application runs.

Requires .NET 8.

```sh
dotnet run --project 12-Learning-Platform/LearningPlatform.csproj
```
