using Xunit;

namespace focal.Tests
{
    public class Method_id_386Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestZeroReturnsOne() { long result = Method_id_386.findFactorialIteratively(0); Assert.Equal(1, result); }
[Fact] internal void TestOneReturnsOne() { long result = Method_id_386.findFactorialIteratively(1); Assert.Equal(1, result); }
[Fact] internal void TestTwoReturnsTwo() { long result = Method_id_386.findFactorialIteratively(2); Assert.Equal(2, result); }
[Fact] internal void TestThreeReturnsSix() { long result = Method_id_386.findFactorialIteratively(3); Assert.Equal(6, result); }
[Fact] internal void TestFourReturnsTwentyFour() { long result = Method_id_386.findFactorialIteratively(4); Assert.Equal(24, result); }
[Fact] internal void TestFiveReturnsOneHundredTwenty() { long result = Method_id_386.findFactorialIteratively(5); Assert.Equal(120, result); }
[Fact] internal void TestTenReturnsCorrectFactorial() { long result = Method_id_386.findFactorialIteratively(10); Assert.Equal(3628800, result); }
[Fact] internal void TestNegativeNumberReturnsOne() { long result = Method_id_386.findFactorialIteratively(-1); Assert.Equal(1, result); }
[Fact] internal void TestNegativeFiveReturnsOne() { long result = Method_id_386.findFactorialIteratively(-5); Assert.Equal(1, result); }
[Fact] internal void TestTwentyReturnsCorrectFactorial() { long result = Method_id_386.findFactorialIteratively(20); Assert.Equal(2432902008176640000, result); }

    }
}
