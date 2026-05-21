using System;
using Calculator;

ICalculator calc = new CalculatorService();

static double ReadDouble(string prompt)
{
    while (true)
    {
        Console.WriteLine(prompt);
        var input = Console.ReadLine();
        if (double.TryParse(input, out var value)) return value;
        Console.WriteLine("Please enter a valid number.");
    }
}

static string ReadOperation()
{
    Console.WriteLine("Enter operation (+, -, *, /) or 'q' to quit:");
    return Console.ReadLine() ?? string.Empty;
}

while (true)
{
    double left = ReadDouble("Enter first number:");
    double right = ReadDouble("Enter second number:");
    string op = ReadOperation();

    if (op.Equals("q", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Exiting...");
        return;
    }

    try
    {
        double result = calc.Compute(op, left, right);
        Console.WriteLine($"Result: {left} {op} {right} = {result}");
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("Cannot divide by zero.");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }
}
