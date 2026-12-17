using Xunit;

namespace focal.Tests
{
    public class Method_id_387Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFibonacciRecursivelyEfficientNIsZeroReturnsPrev() { int n = 0; int val = 10; int prev = 20; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(20, result); }
[Fact] public void TestFibonacciRecursivelyEfficientNIsOneReturnsVal() { int n = 1; int val = 10; int prev = 20; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(10, result); }
[Fact] public void TestFibonacciRecursivelyEfficientNIsFiveReturnsCorrectFibonacci() { int n = 5; int val = 1; int prev = 0; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(5, result); }
[Fact] public void TestFibonacciRecursivelyEfficientNIsSixReturnsCorrectFibonacci() { int n = 6; int val = 1; int prev = 0; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(8, result); }

    }
}
