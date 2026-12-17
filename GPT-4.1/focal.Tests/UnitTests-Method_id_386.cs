using Xunit;

namespace focal.Tests
{
    public class Method_id_386Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroInputReturnsOne() { var result = Method_id_386.findFactorialIteratively(0); Assert.Equal(1, result); }
[Fact] public void TestOneInputReturnsOne() { var result = Method_id_386.findFactorialIteratively(1); Assert.Equal(1, result); }
[Fact] public void TestPositiveInputReturnsFactorial() { var result = Method_id_386.findFactorialIteratively(5); Assert.Equal(120, result); }
[Fact] public void TestLargeInputWithinLongRangeReturnsCorrectResult() { var result = Method_id_386.findFactorialIteratively(10); Assert.Equal(3628800, result); }
[Fact] public void TestNegativeInputReturnsOne() { var result = Method_id_386.findFactorialIteratively(-5); Assert.Equal(1, result); }

    }
}
