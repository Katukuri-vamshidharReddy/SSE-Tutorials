using CalculatorApp;
using Moq;

namespace Calculator.Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void Multiply_TwoNumbers_ReturnsProduct()
        {
            var mockWriter = new Mock<IResultWriter>();
            var calculator = new BasicCalculator(mockWriter.Object);

            double result = calculator.Multiply(5.0, 3.0);

            Assert.Equal(15.0, result);
        }

        [Fact]
        public void Divide_TwoNumbers_ReturnsQuotient()
        {
            var mockWriter = new Mock<IResultWriter>();
            var calculator = new BasicCalculator(mockWriter.Object);

            double result = calculator.Divide(10.0, 2.0);

            Assert.Equal(5.0, result);
        }

        [Fact]
        public void Divide_ByZero_ReturnsNaN()
        {
            var mockWriter = new Mock<IResultWriter>();
            var calculator = new BasicCalculator(mockWriter.Object);

            double result = calculator.Divide(10.0, 0.0);

            Assert.Equal(double.NaN, result);
        }

        [Fact]
        public void Multiply_WhenFileIsLocked_ThrowsIOException()
        {
            var mockWriter = new Mock<IResultWriter>();

            mockWriter
                .Setup(x => x.Write(It.IsAny<string>()))
                .Throws(new IOException("File is locked"));

            var calculator = new BasicCalculator(mockWriter.Object);

            Assert.Throws<IOException>(() => calculator.Multiply(5.0, 3.0));
        }
    }
}