using Xunit;

namespace focal.Tests
{
    public class Method_id_304Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFactorialOfZeroReturnsOne() { var instance = new Method_id_304(); int result = instance.factorial(0); Assert.Equal(1, result); }
[Fact] public void TestFactorialOfOneReturnsOne() { var instance = new Method_id_304(); int result = instance.factorial(1); Assert.Equal(1, result); }
[Theory] [InlineData(2, 2)] [InlineData(3, 6)] [InlineData(4, 24)] [InlineData(5, 120)] [InlineData(10, 3628800)] public void TestFactorialOfPositiveNumbersReturnsExpected(int n, int expected) { var instance = new Method_id_304(); int result = instance.factorial(n); Assert.Equal(expected, result); }

    }
}
