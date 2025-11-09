using NUnit.Framework;
using CalculatorProject;

namespace CalculatorProject_Tests
{
    public class CalculatorTests
    {
        [Test]
        public void TestAddition()
        {
            Calculator calc = new Calculator(10, 5, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(15.0));
        }

        [Test]
        public void TestSubtraction()
        {
            Calculator calc = new Calculator(10, 5, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(5.0));
        }

        [Test]
        public void TestMultiplication()
        {
            Calculator calc = new Calculator(10, 5, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(50.0));
        }

        [Test]
        public void TestDivision()
        {
            Calculator calc = new Calculator(10, 5, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(2.0));
        }

        [Test]
        public void TestDivisionByZero()
        {
            Calculator calc = new Calculator(10, 0, '/');
            Assert.Throws<DivideByZeroException>(() => calc.Calculate());
        }

        [Test]
        public void TestInvalidOperation()
        {
            Calculator calc = new Calculator(10, 5, '%');
            Assert.Throws<ArgumentException>(() => calc.Calculate());
        }

        [Test]
        public void TestNegativeNumbersAddition()
        {
            Calculator calc = new Calculator(-5, -3, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(-8.0));
        }

        [Test]
        public void TestNegativeNumbersSubtraction()
        {
            Calculator calc = new Calculator(-5, -3, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(-2.0));
        }

        [Test]
        public void TestNegativeNumbersMultiplication()
        {
            Calculator calc = new Calculator(-5, -3, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(15.0));
        }

        [Test]
        public void TestNegativeNumbersDivision()
        {
            Calculator calc = new Calculator(-10, -5, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(2.0));
        }

        [Test]
        public void TestZeroAddition()
        {
            Calculator calc = new Calculator(10, 0, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(10.0));
        }

        [Test]
        public void TestZeroSubtraction()
        {
            Calculator calc = new Calculator(10, 0, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(10.0));
        }

        [Test]
        public void TestZeroMultiplication()
        {
            Calculator calc = new Calculator(10, 0, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(0.0));
        }

        [Test]
        public void TestDecimalNumbers()
        {
            Calculator calc = new Calculator(10.5, 2.5, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(13.0));
        }

        [Test]
        public void TestDecimalDivision()
        {
            Calculator calc = new Calculator(10.5, 2.5, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(4.2));
        }

        [Test]
        public void TestLargeNumbers()
        {
            Calculator calc = new Calculator(1000000, 500000, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(1500000.0));
        }

        [Test]
        public void TestSmallNumbers()
        {
            Calculator calc = new Calculator(0.001, 0.002, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(0.003).Within(0.0001));
        }
    }
}

