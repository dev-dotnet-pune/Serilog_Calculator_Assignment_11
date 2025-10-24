using System;
using Serilog;

namespace SerilogCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Configure Serilog
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .WriteTo.File("logs/calculator.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
                .CreateLogger();

            try
            {
                Log.Information("Calculator application started.");

                Console.WriteLine("==== Serilog Calculator ====");
                Console.Write("Enter first number: ");
                double num1 = double.Parse(Console.ReadLine() ?? "0");
                Log.Information("User entered first number: {Num1}", num1);

                Console.Write("Enter operator (+, -, *, /): ");
                string op = Console.ReadLine()?.Trim() ?? "";
                Log.Information("User selected operator: {Operator}", op);

                Console.Write("Enter second number: ");
                double num2 = double.Parse(Console.ReadLine() ?? "0");
                Log.Information("User entered second number: {Num2}", num2);

                double result = 0;

                switch (op)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 == 0)
                        {
                            throw new DivideByZeroException("Division by zero is not allowed.");
                        }
                        result = num1 / num2;
                        break;
                    default:
                        throw new InvalidOperationException($"Invalid operator: {op}");
                }

                Console.WriteLine($"Result: {result}");
                Log.Information("Operation successful. Result: {Result}", result);
            }
            catch (FormatException ex)
            {
                Console.WriteLine("❌ Invalid input. Please enter numeric values.");
                Log.Error(ex, "Invalid number format entered by user.");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("❌ Error: Division by zero.");
                Log.Error(ex, "Attempted division by zero.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Unexpected error: {ex.Message}");
                Log.Fatal(ex, "Unexpected exception occurred.");
            }
            finally
            {
                Log.Information("Calculator application ended.");
                Log.CloseAndFlush();
            }
        }
    }
}
