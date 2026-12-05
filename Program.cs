using System;
using System.IO;

class Logger
{
    private string fileName = "log.txt";
    private int choice;

    public Logger(int choice)
    {
        this.choice = choice;
    }

    public void Log(string message)
    {
        if (choice == 1)
        {
            Console.WriteLine(message);
        }
        else if (choice == 2)
        {
            File.AppendAllText(fileName, message + Environment.NewLine);
        }
    }

    public void Error(string message)
    {
        Console.WriteLine("ERROR: " + message);
        File.AppendAllText(fileName, "ERROR: " + message + Environment.NewLine);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose logging type:");
        Console.WriteLine("1 - Console");
        Console.WriteLine("2 - File");
        int choice = int.Parse(Console.ReadLine());

        Logger logger = new Logger(choice);

        Console.WriteLine("Enter first number:");
        double a = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter second number:");
        double b = double.Parse(Console.ReadLine());

        Console.WriteLine("Choose operation:");
        Console.WriteLine("1 - Addition");
        Console.WriteLine("2 - Subtraction");
        Console.WriteLine("3 - Multiplication");
        Console.WriteLine("4 - Division");
        Console.WriteLine("5 - Percent");
        Console.WriteLine("6 - Power");

        int operation = int.Parse(Console.ReadLine());
        double result = 0;

        switch (operation)
        {
            case 1:
                result = a + b;
                break;

            case 2:
                result = a - b;
                break;

            case 3:
                result = a * b;
                break;

            case 4:
                if (b == 0)
                {
                    logger.Error("Division by zero!");
                    return;
                }
                result = a / b;
                break;

            case 5:
                result = a * b / 100;
                break;

            case 6:
                result = Math.Pow(a, b);
                break;

            default:
                logger.Error("Unknown operation!");
                return;
        }

        string message = "Result: " + result;
        Console.WriteLine(message);
        logger.Log(message);
    }
}