# CsharpPractice

Small .NET 8 console project with simple examples demonstrating basic C# concepts: computing the area of a square and swapping two numbers. Designed for learning and quick experimentation.

**Features**
•	Calculate area of a square (pure logic method).
•	Swap two integers — returns swapped pair as a tuple.
•	Minimal, easy-to-read code suitable for beginners.

**Prerequisites**
•	.NET 8 SDK (dotnet 8.x)
•	Visual Studio 2022/2026 or any editor that supports .NET 8
•	(Optional) Git for source control

**Build and run**
From the repository root:
dotnet build dotnet run --project CsharpPractice
Or open the solution in Visual Studio and run the console app.

**Usage**
When running the app you will be prompted for inputs:
1.	Enter the length of the square -> prints area
2.	Enter two integers -> prints original values, then prints swapped values returned by the swap method
Example console flow:
•	Enter the length of the square:
•	5
•	The area of the square is: 25
•	Enter the first number:
•	3
•	Enter the Second number:
•	7
•	Before swapping: a = 3, b = 7
•	After swapping: a = 7, b = 3

**Project structure (key files)**
•	CsharpPractice/Program.cs — Console wiring: reads input, calls library methods and prints results.
•	CsharpPractice/GettingStartedWithCSharp.cs — Contains:
•	CalculateAreaOfSquare(int side) : int
•	SwapUsingTirdVariable(int a, int b) : (int a, int b)

**Notes & recommendations**
•	Input validation: replace Convert.ToInt32(Console.ReadLine()) with int.TryParse to avoid exceptions on invalid input.
•	Naming: consider renaming SwapUsingTirdVariable → SwapUsingThirdVariable or Swap for clarity.
•	Separation of concerns: core logic methods are static and testable; keep console I/O in Program.cs.
•	Enable nullable reference types in the project and add basic unit tests to practice test-driven development.
•	Alternative swap patterns:
•	Return tuple (current approach)
•	Use ref parameters for in-place swapping: public static void Swap(ref int a, ref int b)
