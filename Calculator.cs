using System;

namespace Calculator
{
    // Simple calculator abstraction. Program depends on this interface
    // so the implementation can change without affecting callers.
    public interface ICalculator
    {
        double Compute(string operation, double left, double right);
        double LastResult { get; }
    }

    // Concrete implementation that performs basic arithmetic.
    // Keeps only the last result (YAGNI: no history storage).
    internal class CalculatorService : ICalculator
    {
        private double lastResult;

        public double LastResult => lastResult;

        public double Compute(string operation, double left, double right)
        {
            if (operation is null) throw new ArgumentNullException(nameof(operation));

            lastResult = operation.Trim() switch
            {
                "+" => left + right,
                "-" => left - right,
                "*" => left * right,
                "/" => right != 0 ? left / right : throw new DivideByZeroException(),
                _ => throw new InvalidOperationException($"Unsupported operation '{operation}'")
            };

            return lastResult;
        }
    }
}
