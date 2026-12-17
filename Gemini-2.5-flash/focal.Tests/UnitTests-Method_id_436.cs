using Xunit;

namespace focal.Tests
{
    public class Method_id_436Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroInputReturnsZero() { long a = 0L; int expected = 0; int actual = Method_id_436.numSetBits(a); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveInputAllOnesReturnsCount() { long a = 111L; int expected = 3; int actual = Method_id_436.numSetBits(a); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveInputMixedDigitsReturnsCountOfNonZeros() { long a = 10203L; int expected = 3; int actual = Method_id_436.numSetBits(a); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveInputAllNonZeroReturnsTotalDigits() { long a = 12345L; int expected = 5; int actual = Method_id_436.numSetBits(a); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeInputReturnsZero() { long a = -123L; int expected = 0; int actual = Method_id_436.numSetBits(a); Assert.Equal(expected, actual); }
[Fact] public void TestSingleDigitNonZeroReturnsOne() { long a = 7L; int expected = 1; int actual = Method_id_436.numSetBits(a); Assert.Equal(expected, actual); }
[Fact] public void TestLargePositiveNumberReturnsCorrectCount() { long a = 9876543210L; int expected = 9; int actual = Method_id_436.numSetBits(a); Assert.Equal(expected, actual); }

    }
}
