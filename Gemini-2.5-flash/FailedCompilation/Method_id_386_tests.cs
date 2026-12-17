using Xunit;

namespace focal.Tests
{
    public class Method_id_386Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsOne() { long expected = 1; long actual = Method_id_386.findFactorialIteratively(0); Assert.Equal(expected, actual); }
[Fact] public void TestOneReturnsOne() { long expected = 1; long actual = Method_id_386.findFactorialIteratively(1); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveNumberReturnsCorrectFactorial() { long expected = 120; long actual = Method_id_386.findFactorialIteratively(5); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeNumberReturnsOne() { long expected = 1; long actual = Method_id_386.findFactorialIteratively(-5); Assert.Equal(expected, actual); }
[Fact] public void TestLargestNumberFittingLongReturnsCorrectFactorial() { long expected = 51090942171709440000L; long actual = Method_id_386.findFactorialIteratively(21); Assert.Equal(expected, actual); }
[Fact] public void TestNumberCausingOverflowReturnsWrappedValue() { long expected = -6402373705728006144L; long actual = Method_id_386.findFactorialIteratively(22); Assert.Equal(expected, actual); }

    }
}
