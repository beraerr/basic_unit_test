using CalculatorProject;

Calculator calc1 = new Calculator(10, 5, '+');
Console.WriteLine($"10 + 5 = {calc1.Calculate()}");

Calculator calc2 = new Calculator(10, 5, '-');
Console.WriteLine($"10 - 5 = {calc2.Calculate()}");

Calculator calc3 = new Calculator(10, 5, '*');
Console.WriteLine($"10 * 5 = {calc3.Calculate()}");

Calculator calc4 = new Calculator(10, 5, '/');
Console.WriteLine($"10 / 5 = {calc4.Calculate()}");

Calculator calc5 = new Calculator(15, 3, '+');
Console.WriteLine($"15 + 3 = {calc5.Calculate()}");

Calculator calc6 = new Calculator(20, 4, '/');
Console.WriteLine($"20 / 4 = {calc6.Calculate()}");

