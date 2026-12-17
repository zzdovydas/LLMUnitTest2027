using Xunit;

namespace focal.Tests
{
    public class Method_id_387Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNEqualsZeroReturnsPrev() { int result = Method_id_387.fibonacciRecursivelyEfficient(0, 5, 3); Assert.Equal(3, result); }
[Fact] internal void TestNEqualsOneReturnsVal() { int result = Method_id_387.fibonacciRecursivelyEfficient(1, 5, 3); Assert.Equal(5, result); }
[Fact] internal void TestNEqualsTwoReturnsCorrectFibonacci() { int result = Method_id_387.fibonacciRecursivelyEfficient(2, 1, 0); Assert.Equal(1, result); }
[Fact] internal void TestNEqualsThreeReturnsCorrectFibonacci() { int result = Method_id_387.fibonacciRecursivelyEfficient(3, 1, 0); Assert.Equal(2, result); }
[Fact] internal void TestNEqualsFourReturnsCorrectFibonacci() { int result = Method_id_387.fibonacciRecursivelyEfficient(4, 1, 0); Assert.Equal(3, result); }
[Fact] internal void TestNEqualsFiveReturnsCorrectFibonacci() { int result = Method_id_387.fibonacciRecursivelyEfficient(5, 1, 0); Assert.Equal(5, result); }
[Fact] internal void TestNEqualsTenReturnsCorrectFibonacci() { int result = Method_id_387.fibonacciRecursivelyEfficient(10, 1, 0); Assert.Equal(55, result); }
[Fact] internal void TestCustomInitialValues() { int result = Method_id_387.fibonacciRecursivelyEfficient(5, 2, 1); Assert.Equal(13, result); }
[Fact] internal void TestLargerNValue() { int result = Method_id_387.fibonacciRecursivelyEfficient(15, 1, 0); Assert.Equal(610, result); }
[Fact] internal void TestZeroInitialValues() { int result = Method_id_387.fibonacciRecursivelyEfficient(0, 0, 0); Assert.Equal(0, result); }
[Fact] internal void TestNegativeInitialValues() { int result = Method_id_387.fibonacciRecursivelyEfficient(3, -1, -2); Assert.Equal(-2, result); }

    }
}
