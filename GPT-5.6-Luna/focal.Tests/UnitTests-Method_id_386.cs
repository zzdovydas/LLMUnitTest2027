using Xunit;

namespace focal.Tests
{
    public class Method_id_386Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroReturnsOne() { var result = Method_id_386.findFactorialIteratively(0); Assert.Equal(1L, result); }
[Fact] void TestNegativeNumberReturnsOne() { var result = Method_id_386.findFactorialIteratively(-5); Assert.Equal(1L, result); }
[Fact] void TestOneReturnsOne() { var result = Method_id_386.findFactorialIteratively(1); Assert.Equal(1L, result); }
[Fact] void TestPositiveNumberReturnsFactorial() { var result = Method_id_386.findFactorialIteratively(5); Assert.Equal(120L, result); }
[Fact] void TestLargestNonOverflowingIntFactorialReturnsExpectedValue() { var result = Method_id_386.findFactorialIteratively(20); Assert.Equal(2432902008176640000L, result); }

    }
}
