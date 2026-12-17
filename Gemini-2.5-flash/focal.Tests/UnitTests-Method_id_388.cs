using Xunit;

namespace focal.Tests
{
    public class Method_id_388Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFibonacciIterativelyReturnsZeroForNIsZero() { int n = 0; int expected = 0; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }
[Fact] public void TestFibonacciIterativelyReturnsOneForNIsOne() { int n = 1; int expected = 1; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }
[Fact] public void TestFibonacciIterativelyReturnsOneForNIsTwo() { int n = 2; int expected = 1; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }
[Fact] public void TestFibonacciIterativelyReturnsCorrectValueForNIsThree() { int n = 3; int expected = 2; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }
[Fact] public void TestFibonacciIterativelyReturnsCorrectValueForNIsFive() { int n = 5; int expected = 5; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }
[Fact] public void TestFibonacciIterativelyReturnsCorrectValueForLargerN() { int n = 10; int expected = 55; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }
[Fact] public void TestFibonacciIterativelyReturnsOneForNegativeN() { int n = -5; int expected = 1; int actual = Method_id_388.fibonacciIteratively(n); Assert.Equal(expected, actual); }

    }
}
