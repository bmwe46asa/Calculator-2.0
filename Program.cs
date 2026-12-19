using System;

class Calculator
{
    static void Main()
    {
        
        Console.WriteLine("====CALCULATOR 2.0====");
        while (true)
        {
                     Console.WriteLine("Enter first number:");
                     double a;
                     double b;
                    string? input = Console.ReadLine(); 
         if (input == null)
            {
                Console.WriteLine("Input ended. Calculator is closing.");
                break;
            }
       else if (input?.ToLower().Trim() == "exit")
            {
                break;
            }
        else if (double.TryParse(input, out a))
            {
                Console.WriteLine("First number:" + a);
            }
         else
            {
                Console.WriteLine("Invalid number!");
                continue;
            }
                      Console.WriteLine("Enter second number:"); 
                      string? input2 = Console.ReadLine();
             if(input2 == null)
            {
                Console.WriteLine("Input ended. Calculator is closing.");
                break;
            }
           else if (input2?.ToLower().Trim() == "exit")
            {
                break;
            }
            else if(double.TryParse(input2, out  b))
            {
                Console.WriteLine("Second number:" + b);
            }
            else
            {
                Console.WriteLine("Invalid number!");
                continue;
            }
         while (true)
           {
             Console.WriteLine("Enter operation (+, -, *, /):");
        string? operation = Console.ReadLine();
        if (operation == null)
                {
                    Console.WriteLine("Invalid operation!");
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
            double difference = Subtract(a, b);
            Console.WriteLine($"{a} - {b} = {difference}");
            break;
        }
        else if (operation == "*")
        {
            double product = Multiply(a, b);
            Console.WriteLine($"{a} * {b} = {product}");
            break;
        }
        else if (operation == "/" && b!=0)
        {
             double quotient = Divide(a, b);
             Console.WriteLine($"{a} / {b} = {quotient}");
             break;
        }
        else if (operation == "/" && b==0)
            {
                Console.WriteLine("Cannot divide by zero!");
                continue;
            }
        else
        {
            Console.WriteLine("invalid operation");
            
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
        return a-b;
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
   
}
