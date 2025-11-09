namespace CalculatorProject
{
    public class Calculator
    {
        private readonly double variableA;
        private readonly double variableB;
        private readonly char operation;

        public Calculator(double a, double b, char op)
        {
            variableA = a;
            variableB = b;
            operation = op;
        }

        public double Calculate()
        {
            return operation switch
            {
                '+' => variableA + variableB,
                '-' => variableA - variableB,
                '*' => variableA * variableB,
                '/' => variableB == 0 ? throw new DivideByZeroException("Division by zero is not allowed") : variableA / variableB,
                _ => throw new ArgumentException("Invalid operation. Supported operations are: +, -, *, /")
            };
        }
    }
}

