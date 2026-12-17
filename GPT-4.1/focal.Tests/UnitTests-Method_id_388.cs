using Xunit;

namespace focal.Tests
{
    public class Method_id_388Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FibonacciIterativelyInputZeroReturnsZero() { var result = Method_id_388.fibonacciIteratively(0); Assert.Equal(0, result); }
[Fact] public void FibonacciIterativelyInputOneReturnsOne() { var result = Method_id_388.fibonacciIteratively(1); Assert.Equal(1, result); }
[Fact] public void FibonacciIterativelyInputTwoReturnsOne() { var result = Method_id_388.fibonacciIteratively(2); Assert.Equal(1, result); }
[Fact] public void FibonacciIterativelyInputFiveReturnsFive() { var result = Method_id_388.fibonacciIteratively(5); Assert.Equal(5, result); }
[Fact] public void FibonacciIterativelyInputTenReturnsFiftyFive() { var result = Method_id_388.fibonacciIteratively(10); Assert.Equal(55, result); }

    }
}
