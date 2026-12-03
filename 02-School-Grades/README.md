# School Grades

A C# console application using a two-dimensional array. Rows represent students and columns represent subjects.

The program reads the dimensions and grades (0–100), displays the full table, calculates each student's total and average, finds the maximum grade, and counts grades strictly greater than 90.

## Run

Requires .NET 8 SDK.

```sh
dotnet run --project 02-School-Grades/SchoolGrades.csproj
```

For example, with two students and two subjects, grades 95, 85, 90, 100 produce totals 180 and 190, averages 90 and 95, maximum 100, and two grades above 90.
