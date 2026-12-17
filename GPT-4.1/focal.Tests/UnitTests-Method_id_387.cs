using Xunit;

namespace focal.Tests
{
    public class Method_id_387Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNEqualsZeroReturnsPrev() { int n = 0; int val = 5; int prev = 3; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(prev, result); }
[Fact] public void TestNEqualsOneReturnsVal() { int n = 1; int val = 8; int prev = 4; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(val, result); }
[Fact] public void TestNGreaterThanOneReturnsCorrectFibonacci() { int n = 5; int val = 1; int prev = 0; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(5, result); }
[Fact] public void TestNEqualTwoWithArbitraryValues() { int n = 2; int val = 7; int prev = 3; int result = Method_id_387.fibonacciRecursivelyEfficient(n, val, prev); Assert.Equal(13, result); }

    }
}
