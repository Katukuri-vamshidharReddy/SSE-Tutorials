namespace CalculatorApp
{
    public class BasicCalculator
    {
        private readonly IResultWriter _writer;

        public BasicCalculator(IResultWriter writer)
        {
            _writer = writer;
        }

        public double Multiply(double a, double b)
        {
            double result = a * b;
            _writer.Write($"{a} * {b} = {result}");
            return result;
        }

        public double Divide(double a, double b)
        {
            double result = b == 0 ? double.NaN : a / b;

            _writer.Write($"{a} / {b} = {result}");
            return result;
        }
    }
}