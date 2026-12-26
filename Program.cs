using System;

class Calculator
{
    static void Main()
    {
        Console.WriteLine("====CALCULATOR 2.0====");

        while (true)
        {
            double? first = GetNumber();
            if (first == null)
            {
                return;
            }
            double a = first.Value;

            double? second = GetNumber();

            if (second == null)
            {
                return;
            }
            double b = second.Value;

            while (true)
            {
                Console.WriteLine("Enter operation (+, -, *, /):");
                string? operation = Console.ReadLine();

                if (operation == null)
                {
                    Console.WriteLine("Input ended. Calculator is closing.");
                    return;
                }

                if (operation == "+")
                {
                    double result = Add(a, b);
                    Console.WriteLine($"{a} + {b} = {result}");
                    break;
                }
                else if (operation == "-")
                {
                    double result = Subtract(a, b);
                    Console.WriteLine($"{a} - {b} = {result}");
                    break;
                }
                else if (operation == "*")
                {
                    double result = Multiply(a, b);
                    Console.WriteLine($"{a} * {b} = {result}");
                    break;
                }
                else if (operation == "/" && b != 0)
                {
                    double result = Divide(a, b);
                    Console.WriteLine($"{a} / {b} = {result}");
                    break;
                }
                else if (operation == "/" && b == 0)
                {
                    Console.WriteLine("Cannot divide by zero!");
                    continue;
                }
                else if (operation.ToLower().Trim() == "exit")
            {
                break;
            }
                else
                {
                    Console.WriteLine("Invalid operation!");
                }
            }
        }
    }

    public static double Add(double a, double b)
    {
        return a + b;
    }

    public static double Multiply(double a, double b)
    {
        return a * b;
    }

    public static double Subtract(double a, double b)
    {
        return a - b;
    }

    public static double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Cannot divide by zero!");
            return double.NaN;
        }
        else
        {
            return a / b;
        }
    }

    public static double? GetNumber()
    {
        while (true)
        {
            Console.WriteLine("Enter a number:");
            string? input = Console.ReadLine();

            if (input == null)
            {
                Console.WriteLine("Input ended. Calculator is closing.");
                break;
            }
            else if (input.ToLower().Trim() == "exit")
            {
                break;
            }
            else if (double.TryParse(input, out double number))
            {
                return number;
            }
            else
            {
                Console.WriteLine("Invalid number!");
                continue;
            }
        }

        return null;
    }
}