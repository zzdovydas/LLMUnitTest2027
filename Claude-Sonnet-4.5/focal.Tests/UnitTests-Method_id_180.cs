using Xunit;

namespace focal.Tests
{
    public class Method_id_180Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestFactorialOfZeroReturnsOne() { double result = Method_id_180.GetFactorial(0); Assert.Equal(1, result); }
[Fact] internal void TestFactorialOfOneReturnsOne() { double result = Method_id_180.GetFactorial(1); Assert.Equal(1, result); }
[Fact] internal void TestFactorialOfTwoReturnsTwo() { double result = Method_id_180.GetFactorial(2); Assert.Equal(2, result); }
[Fact] internal void TestFactorialOfThreeReturnsSix() { double result = Method_id_180.GetFactorial(3); Assert.Equal(6, result); }
[Fact] internal void TestFactorialOfFourReturnsTwentyFour() { double result = Method_id_180.GetFactorial(4); Assert.Equal(24, result); }
[Fact] internal void TestFactorialOfFiveReturnsOneHundredTwenty() { double result = Method_id_180.GetFactorial(5); Assert.Equal(120, result); }
[Fact] internal void TestFactorialOfTenReturnsCorrectValue() { double result = Method_id_180.GetFactorial(10); Assert.Equal(3628800, result); }

    }
}
