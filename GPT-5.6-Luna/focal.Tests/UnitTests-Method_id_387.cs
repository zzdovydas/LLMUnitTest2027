using Xunit;

namespace focal.Tests
{
    public class Method_id_387Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroReturnsPreviousValue() { var result = Method_id_387.fibonacciRecursivelyEfficient(0, 100, -7); Assert.Equal(-7, result); }
[Fact] void TestOneReturnsCurrentValue() { var result = Method_id_387.fibonacciRecursivelyEfficient(1, -13, 100); Assert.Equal(-13, result); }
[Fact] void TestTwoReturnsSumOfCurrentAndPreviousValues() { var result = Method_id_387.fibonacciRecursivelyEfficient(2, 8, 5); Assert.Equal(13, result); }
[Fact] void TestPositiveInputRecursivelyComputesValue() { var result = Method_id_387.fibonacciRecursivelyEfficient(7, 1, 0); Assert.Equal(13, result); }

    }
}
