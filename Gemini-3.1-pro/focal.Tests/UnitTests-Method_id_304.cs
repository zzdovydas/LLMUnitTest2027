using Xunit;

namespace focal.Tests
{
    public class Method_id_304Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFactorialZeroReturnsOne() { var obj = new Method_id_304(); var result = obj.factorial(0); Assert.Equal(1, result); }
[Theory] [InlineData(1, 1)] [InlineData(2, 2)] [InlineData(3, 6)] [InlineData(5, 120)] [InlineData(10, 3628800)] public void TestFactorialPositiveNumbersReturnsCorrectResult(int input, int expected) { var obj = new Method_id_304(); var result = obj.factorial(input); Assert.Equal(expected, result); }

    }
}
