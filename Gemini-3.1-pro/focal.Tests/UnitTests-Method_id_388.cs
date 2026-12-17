using Xunit;

namespace focal.Tests
{
    public class Method_id_388Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNIsZeroReturnsZero() { int n = 0; int expected = 0; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }
[Fact] public void TestNIsOneReturnsOne() { int n = 1; int expected = 1; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }
[Fact] public void TestNIsTwoReturnsOne() { int n = 2; int expected = 1; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }
[Theory] [InlineData(3, 2)] [InlineData(4, 3)] [InlineData(5, 5)] [InlineData(10, 55)] public void TestNIsGreaterThanTwoReturnsCorrectFibonacci(int n, int expected) { int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }
[Fact] public void TestNIsNegativeReturnsOne() { int n = -1; int expected = 1; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }

    }
}
