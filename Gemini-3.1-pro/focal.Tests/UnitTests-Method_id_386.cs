using Xunit;

namespace focal.Tests
{
    public class Method_id_386Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0, 1L)] [InlineData(1, 1L)] [InlineData(5, 120L)] [InlineData(10, 3628800L)] [InlineData(20, 2432902008176640000L)] public void FindFactorialIterativelyReturnsExpectedResults(int number, long expected) { long result = Method_id_386.findFactorialIteratively(number); Assert.Equal(expected, result); }
[Fact] public void FindFactorialIterativelyNegativeNumberReturnsOne() { int number = -5; long expected = 1L; long result = Method_id_386.findFactorialIteratively(number); Assert.Equal(expected, result); }

    }
}
