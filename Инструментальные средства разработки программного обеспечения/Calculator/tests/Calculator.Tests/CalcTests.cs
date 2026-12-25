using Calculator;
using Xunit;

namespace Calculator.Tests
{
    public class CalcTests
    {
        private Calc calc = new Calc();

        [Fact]
        public void AddTest()
        {
            Assert.Equal(5, calc.Add(2, 3));
        }

        [Fact]
        public void SubtractTest()
        {
            Assert.Equal(1, calc.Subtract(3, 2));
        }

        [Fact]
        public void MultiplyTest()
        {
            Assert.Equal(6, calc.Multiply(2, 3));
        }

        [Fact]
        public void DivideTest()
        {
            Assert.Equal(2, calc.Divide(6, 3));
        }

        [Fact]
        public void DivideByZeroTest()
        {
            Assert.Throws<DivideByZeroException>(() => calc.Divide(1, 0));
        }
    }
}
