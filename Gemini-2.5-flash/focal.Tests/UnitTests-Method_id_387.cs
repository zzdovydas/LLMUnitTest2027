using Xunit;

namespace focal.Tests
{
    public class Method_id_387Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFibonacciNIsZeroReturnsCorrectValue() { int n = 0; int expected = 0; int actual = Method_id_387.fibonacciRecursivelyEfficient(n, 1, 0); Assert.Equal(expected, actual); }
[Fact] public void TestFibonacciNIsOneReturnsCorrectValue() { int n = 1; int expected = 1; int actual = Method_id_387.fibonacciRecursivelyEfficient(n, 1, 0); Assert.Equal(expected, actual); }
[Fact] public void TestFibonacciNIsTwoReturnsCorrectValue() { int n = 2; int expected = 1; int actual = Method_id_387.fibonacciRecursivelyEfficient(n, 1, 0); Assert.Equal(expected, actual); }
[Fact] public void TestFibonacciNIsSmallPositiveReturnsCorrectValue() { int n = 5; int expected = 5; int actual = Method_id_387.fibonacciRecursivelyEfficient(n, 1, 0); Assert.Equal(expected, actual); }
[Fact] public void TestFibonacciNIsLargerPositiveReturnsCorrectValue() { int n = 10; int expected = 55; int actual = Method_id_387.fibonacciRecursivelyEfficient(n, 1, 0); Assert.Equal(expected, actual); }

    }
}
