using Xunit;

namespace focal.Tests
{
    public class Method_id_436Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsZero() { long input = 0L; int result = Method_id_436.numSetBits(input); Assert.Equal(0, result); }
[Fact] public void TestNegativeInputReturnsZero() { long input = -12345L; int result = Method_id_436.numSetBits(input); Assert.Equal(0, result); }
[Fact] public void TestSingleNonzeroDigitReturnsOne() { long input = 7L; int result = Method_id_436.numSetBits(input); Assert.Equal(1, result); }
[Fact] public void TestInputContainingZeroDigitsCountsOnlyNonzeroDigits() { long input = 1000L; int result = Method_id_436.numSetBits(input); Assert.Equal(1, result); }
[Fact] public void TestMixedDigitsReturnsNumberOfNonzeroDigits() { long input = 10101L; int result = Method_id_436.numSetBits(input); Assert.Equal(3, result); }
[Fact] public void TestLongMaxValueCountsNonzeroDecimalDigits() { long input = long.MaxValue; int result = Method_id_436.numSetBits(input); Assert.Equal(17, result); }]} мазuy

    }
}
