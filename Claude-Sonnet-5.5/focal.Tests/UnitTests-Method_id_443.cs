using Xunit;

namespace focal.Tests
{
    public class Method_id_443Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsZero() { int input = 0; int result = Method_id_443.Reverse(input); Assert.Equal(0, result); }
[Fact] public void TestPositiveNumberReturnsReversed() { int input = 123; int result = Method_id_443.Reverse(input); Assert.Equal(321, result); }
[Fact] public void TestNegativeNumberReturnsReversedNegative() { int input = -123; int result = Method_id_443.Reverse(input); Assert.Equal(-321, result); }
[Fact] public void TestTrailingZerosAreDropped() { int input = 120; int result = Method_id_443.Reverse(input); Assert.Equal(21, result); }
[Fact] public void TestSingleNegativeNineReturnsZero() { int input = -9; int result = Method_id_443.Reverse(input); Assert.Equal(0, result); }
[Fact] public void TestNegativeNumberEndingWithNineReturnsZero() { int input = -19; int result = Method_id_443.Reverse(input); Assert.Equal(0, result); }
[Fact] public void TestNegativeNumberEndingWithEightReturnsReversed() { int input = -128; int result = Method_id_443.Reverse(input); Assert.Equal(-821, result); }
[Fact] public void TestSingleDigitReturnsSame() { int input = 7; int result = Method_id_443.Reverse(input); Assert.Equal(7, result); }
[Fact] public void TestOverflowWrapsAround() { int input = 1534236469; int result = Method_id_443.Reverse(input); Assert.Equal(1056389759, result); }

    }
}
