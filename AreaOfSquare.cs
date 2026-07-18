using System;

public class AreaOfSquare
{
	public AreaOfSquare()
	{
		Console.WriteLine("Enter the length of the square:");
		int side = Convert.ToInt32(Console.ReadLine());
		int area = side * side;
		Console.WriteLine($"The area of the square is: {area}");
    }
}
