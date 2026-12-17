using Xunit;

namespace focal.Tests
{
    public class Method_id_180Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsOne() { int number = 0; double result = Method_id_180.GetFactorial(number); Assert.Equal(1, result); }
[Fact] public void TestOneReturnsOne() { int number = 1; double result = Method_id_180.GetFactorial(number); Assert.Equal(1, result); }
[Theory] [InlineData(2, 2)] [InlineData(3, 6)] [InlineData(5, 120)] [InlineData(10, 3628800)] public void TestPositiveNumbersReturnFactorial(int number, double expected) { double result = Method_id_180.GetFactorial(number); Assert.Equal(expected, result); }
[Fact] public void TestNegativeNumberReturnsOne() { int number = -5; double result = Method_id_180.GetFactorial(number); Assert.Equal(1, result); }
[Fact] public void TestLargeNumberReturnsInfinity() { int number = 171; double result = Method_id_180.GetFactorial(number); Assert.True(double.IsPositiveInfinity(result)); }

    }
}
