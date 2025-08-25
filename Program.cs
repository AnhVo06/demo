using System.Security.Cryptography;
using System.Threading.Channels;
using System.Transactions;

internal class Program
{
    private static void Main(string[] args)
    {
        //Ex01();
        //Ex02();
        //Ex03();
        Ex04();
    }
    static void Ex01()
    {
        //Write a program to check whether a triangle is Equilateral, Isosceles or Scalene.
        Console.WriteLine("Enter your first side (a): ");
        double a = double.Parse(Console.ReadLine());
        Console.WriteLine("Enter your second side (b): ");
        double b = double.Parse(Console.ReadLine());
        Console.WriteLine("Enter your third side (c): ");
        double c = double.Parse(Console.ReadLine());
        if (a + b > c && b + c > a && a + c > b)
        {
            if (a == b && b == c)
            {
                Console.WriteLine("Your triangle is Equilateral");
            }
            else if (a == b || b == c || a == c)
            {
                Console.WriteLine("Your triangle is Isosceles");
            }
            else
            {
                Console.WriteLine("Your triangle is Isosceles");
            }
        }
        else
        {
            Console.WriteLine("Invalid Triangle");
        }
    }
    static void Ex02()
    {
        //Write a program to read 10 numbers and find their average and sum.
        Console.WriteLine("Here are 10 random numbers: ");
        Random rnd = new Random();
        int sum = 0;
        int[] numbers = new int[100];
        for (int i = 0; i <= 10; i++)
        {
            numbers[i] = rnd.Next(1, 101);
            sum += numbers[i];
            Console.WriteLine(numbers[i]);
        }
        double average = sum / 10.0;
        Console.WriteLine("Sum of these numbers: " + sum);
        Console.WriteLine("Average of these numbers: " + average);
    }
    static void Ex03()
    {
        //Write a program to display the multiplication table of a given integer
        Console.WriteLine("Enter an integer: ");
        int i = int.Parse(Console.ReadLine());
        Console.WriteLine($"The multiplication table for {i} is: ");
        for (int j = 1; j <= 10; j++)
        {
            Console.WriteLine($"{i} * {j} = {i * j}");
        }
    }
    static void Ex04()
    {
        //Write a program to display a pattern like triangles with a number.
        Console.WriteLine("Enter your rows: ");
        int rows = int.Parse(Console.ReadLine());
        int number = 1;
        int i;
        Console.WriteLine("Here are some patterns with numbers:");
        Console.WriteLine("1");
        for (i = 1; i <= rows; i++) ;
        {
            for (int j = 1; j <= number; j++)
            {
                Console.Write(number + " ");
            }
        }
        Console.WriteLine("2");
        for (i = 1; i <= rows; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(number + " ");
                number++;
            }
            Console.WriteLine();
        }
    }
}