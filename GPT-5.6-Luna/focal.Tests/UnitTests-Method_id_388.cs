using Xunit;

namespace focal.Tests
{
    public class Method_id_388Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroInputReturnsZero() { int input = 0; int actual = Method_id_388.fibonacciIteratively(input); Assert.Equal(0, actual); }
[Fact] void TestNegativeInputReturnsOne() { int input = -1; int actual = Method_id_388.fibonacciIteratively(input); Assert.Equal(1, actual); }
[Fact] void TestOneInputReturnsOne() { int input = 1; int actual = Method_id_388.fibonacciIteratively(input); Assert.Equal(1, actual); }
[Fact] void TestTwoInputReturnsOne() { int input = 2; int actual = Method_id_388.fibonacciIteratively(input); Assert.Equal(1, actual); }
[Fact] void TestPositiveInputReturnsExpectedFibonacciValue() { int input = 10; int actual = Method_id_388.fibonacciIteratively(input); Assert.Equal(55, actual); }

    }
}
