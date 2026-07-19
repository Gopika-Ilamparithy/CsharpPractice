//1.Calculate the area of a square using the AreaOfSquare class
Console.WriteLine("Enter the length of the square:");
int side = Convert.ToInt32(Console.ReadLine());
int area = GettingStartedWithCSharp.CalculateAreaOfSquare(side);
Console.WriteLine($"The area of the square is: {area}");

//2.Swap two numbers using the SwapUsingTirdVariable method
Console.WriteLine("Enter the first number:");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter the Second number:");
int num2 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Before swapping: num1 = {num1}, num2 = {num2}");
var (swappedNum1, swappedNum2) = GettingStartedWithCSharp.SwapUsingTirdVariable(num1, num2);
Console.WriteLine($"After swapping Using Tird Variable: a = {swappedNum1}, b = {swappedNum2}");

//3.Swap two numbers using the SwapWithoutTirdVariable method
var (Num1, Num2) = GettingStartedWithCSharp.SwapWithoutTirdVariable(num1, num2);
Console.WriteLine($"After swapping Without Tird Variable: a = {Num1}, b = {Num2}");

//4.Sum of all numbers using SumOfAllNumbers Method
Console.WriteLine("Enter the number:");
int n = Convert.ToInt32(Console.ReadLine());
int sum = GettingStartedWithCSharp.SumOfAllNumbers(n);
Console.WriteLine($"The sum of all numbers is: {sum}");

//5.Check whether a Character Is Alphabet or Not using CharIsAlphabetOrNot Method
Console.WriteLine("Enter a character:");
char character = Convert.ToChar(Console.ReadLine());
Console.WriteLine(
    GettingStartedWithCSharp.CharIsAlphabetOrNot(character)
        ? $"The {character} character is an alphabet."
        : $"The {character} character is not an alphabet."
);

//6.Check if a Number Is Even or Odd using IsEvenOrOdd Method
Console.Write("Enter a number: ");
var input = Console.ReadLine();
if (!int.TryParse(input, out int num))
{
    Console.WriteLine("Invalid number — enter only a number.");
}
else
{
    Console.WriteLine(
        GettingStartedWithCSharp.IsOddOrEven(num)
        ? $"The {num} number is an even number."
        : $"The {num} number is an odd number."
    );
}

//7.check whether a Number Is Positive or Negative using IsPositiveOrNegative Method
Console.WriteLine("Enter a number:");
int number = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(
    GettingStartedWithCSharp.IsPositiveOrNegative(number)
    ? $"The {number} number is a positive number."
    : $"The {number} number is a negative number."
    );

//8.Check wthether a Number Is Vowel or Consonant using IsVowelOrConsonant Method
Console.WriteLine("Enter a character:");
char character8 = Convert.ToChar(Console.ReadLine());
Console.WriteLine(
    GettingStartedWithCSharp.IsVowelOrConsonant(character8)
    ? $"The {character8} character is a vowel."
    : $"The {character8} character is a consonant."
    );

//9. Find the Largest Number among the Four Numbers using FindLargestNumber Method
Console.WriteLine("Enter first number :");
int numOne = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter two number :");
int numTwo = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter three number :");
int numThree = Convert.ToInt32(Console.ReadLine());
int LargestNum = GettingStartedWithCSharp.FindLargestNumber(numOne, numTwo, numThree);
Console.WriteLine($"The largest number among {numOne}, {numTwo}, and {numThree} is: {LargestNum}");

//10. Check whether a year is a Leap Year or not using IsLeapYear Method
Console.WriteLine("Enter a year:");
int year = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(
    GettingStartedWithCSharp.IsLeapYear(year)
    ? $"The {year} year is a leap year"
    : $"The {year} year is not a leap year"
    );

//11. Display the Fibonacci Series using FibanacciSeries Method
Console.WriteLine("Enter the number of terms for the Fibonacci series:");
int terms = Convert.ToInt32(Console.ReadLine());
int[] fibonacciSeries = GettingStartedWithCSharp.FibanacciSeries(terms);
foreach (int term in fibonacciSeries)
{
    Console.Write(term + " ");
}

//12. Find the Highest Common Factor (HCF) or Greatest Common Factor (GCD) of a Number using FindHCF Method(Euclidean Algorithm)
Console.WriteLine("Enter the first number:");
int FirstNum = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter the second number:");
int SecondNum = Convert.ToInt32(Console.ReadLine());
int hcf = GettingStartedWithCSharp.FindHCF(FirstNum, SecondNum);
Console.WriteLine($"The HCF of the {FirstNum} and {SecondNum} is:{hcf}");


