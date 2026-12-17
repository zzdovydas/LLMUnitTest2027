using Xunit;

namespace focal.Tests
{
    public class Method_id_386Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0, 1L)] [InlineData(1, 1L)] [InlineData(2, 2L)] [InlineData(5, 120L)] [InlineData(10, 3628800L)] [InlineData(20, 2432902008176640000L)] public void TestFindFactorialIterativelyReturnsExpectedValue(int number, long expected) { long actual = Method_id_386.findFactorialIteratively(number); Assert.Equal(expected, actual); }
[Theory] [InlineData(-1)] [InlineData(-5)] [InlineData(-100)] public void TestFindFactorialIterativelyNegativeNumberReturnsOne(int number) { long actual = Method_id_386.findFactorialIteratively(number); Assert.Equal(1L, actual); }
[Fact] public void TestFindFactorialIterativelyLoopExecutesMultipleIterations() { int number = 7; long actual = Method_id_386.findFactorialIteratively(number); Assert.Equal(5040L, actual); }

    }
}
