using Xunit;

namespace focal.Tests
{
    public class Method_id_388Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFibonacciZeroReturnsZero() { int n = 0; int result = Method_id_388.fibonacciIteratively(n); Assert.Equal(0, result); }
[Fact] public void TestFibonacciOneReturnsOne() { int n = 1; int result = Method_id_388.fibonacciIteratively(n); Assert.Equal(1, result); }
[Theory] [InlineData(2, 1)] [InlineData(3, 2)] [InlineData(4, 3)] [InlineData(5, 5)] [InlineData(6, 8)] [InlineData(10, 55)] [InlineData(20, 6765)] public void TestFibonacciMultipleValuesReturnsExpected(int n, int expected) { int result = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, result); }
[Fact] public void TestFibonacciNegativeReturnsOne() { int n = -5; int result = Method_id_388.fibonacciIteratively(n); Assert.Equal(1, result); }

    }
}
