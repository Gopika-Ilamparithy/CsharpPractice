using System;

public class GettingStartedWithCSharp
{
	public static int CalculateAreaOfSquare(int side) => side * side;

    public static (int a, int b) SwapUsingTirdVariable(int a, int b) {
        int temp = a;
        a = b;
        b = temp;
        return (a, b);
    }
    public static (int num1, int num2) SwapWithoutTirdVariable(int num1, int num2)
    {
        num1 = num1 ^ num2;
        num2 = num1 ^ num2;
        num1 = num1 ^ num2;
        return (num1, num2);
    }
    public static int SumOfAllNumbers(int n)
    {
        int rem, sum = 0;
        while (n > 0)
        {
            rem = n % 10;
            sum += rem;
            n /= 10;
        }
        return sum;
    }
    public static bool CharIsAlphabetOrNot(char character)
    {
        if ((character >= 'a' && character <= 'z') || (character >= 'A' && character <= 'Z'))
        {
            return true;
        }
        return false;
    }

    public static bool IsOddOrEven(int num)
    {
        if (num % 2 == 0)
        {
            return true;
        }
        return false;
    }
    public static bool IsPositiveOrNegative(int number)
    {
        if (number >= 0)
        {
            return true;
        }
        return false;
    }

    public static bool IsVowelOrConsonant(char character)
    {
        if (character == 'a' || character == 'e' || character == 'i' || character == 'o' || character == 'u' ||
            character == 'A' || character == 'E' || character == 'I' || character == 'O' || character == 'U')
        {
            return true;
        }
        return false;
    }

    public static int FindLargestNumber(int num1, int num2, int num3)
    {
        if(num1 >= num2 && num1 >= num3)
        {
            return num1;
        }
        else if (num2 >= num1 && num2 >= num3)
        {
            return num2;
        }
        else
        {
            return num3;
        }
    }

    public static bool IsLeapYear(int year)
    {
        if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0))
        {
            return true;
        }
        return false;
    }
    public static int[] FibanacciSeries(int n)
    {
        int[] series = new int[n];
        series[0] = 0;
        series[1] = 1;
        for (int i = 2; i < n; i++)
        {
            series[i] = series[i - 1] + series[i - 2];
        }
        return series;
    }
    public static int FindHCF(int num1, int num2)
    {
        while(num2 != 0)
        {
            int rem = num1 % num2;
            num1 = num2;
            num2 = rem;
        }
        return num1;
    }
}
