using Xunit;

namespace focal.Tests
{
    public class Method_id_436Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAllZerosReturnsZero() { long input = 0; int result = Method_id_436.numSetBits(input); Assert.Equal(0, result); }
[Fact] public void TestSingleOneReturnsOne() { long input = 1; int result = Method_id_436.numSetBits(input); Assert.Equal(1, result); }
[Fact] public void TestMultipleOnesReturnsCorrectCount() { long input = 1111; int result = Method_id_436.numSetBits(input); Assert.Equal(4, result); }
[Fact] public void TestMixedDigitsReturnsCorrectCount() { long input = 101010; int result = Method_id_436.numSetBits(input); Assert.Equal(3, result); }
[Fact] public void TestNumberWithNoOnesReturnsZero() { long input = 0; int result = Method_id_436.numSetBits(input); Assert.Equal(0, result); }
[Fact] public void TestLargeNumber() { long input = 1101101101011001; int result = Method_id_436.numSetBits(input); Assert.Equal(10, result); }
[Fact] public void TestNumberWithTrailingZeros() { long input = 1000; int result = Method_id_436.numSetBits(input); Assert.Equal(1, result); }

    }
}
