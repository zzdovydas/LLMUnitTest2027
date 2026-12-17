using Xunit;

namespace focal.Tests
{
    public class Method_id_436Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsZero() { long input = 0; int result = Method_id_436.numSetBits(input); Assert.Equal(0, result); }
[Fact] public void TestNegativeNumberReturnsZero() { long input = -101; int result = Method_id_436.numSetBits(input); Assert.Equal(0, result); }
[Fact] public void TestSingleOneReturnsOne() { long input = 1; int result = Method_id_436.numSetBits(input); Assert.Equal(1, result); }
[Fact] public void TestBinaryWithLeadingZerosDigitsCountsOnes() { long input = 11; int result = Method_id_436.numSetBits(input); Assert.Equal(2, result); }
[Fact] public void TestBinaryWithZerosAndOnesCountsOnlyOnes() { long input = 101101; int result = Method_id_436.numSetBits(input); Assert.Equal(4, result); }
[Fact] public void TestBinaryEndingWithZeroSkipsZeroDigits() { long input = 1000; int result = Method_id_436.numSetBits(input); Assert.Equal(1, result); }
[Theory] [InlineData(10, 1)] [InlineData(111, 3)] [InlineData(1010101, 4)] [InlineData(100000, 1)] public void TestVariousBinaryNumbers(long input, int expected) { int result = Method_id_436.numSetBits(input); Assert.Equal(expected, result); }

    }
}
