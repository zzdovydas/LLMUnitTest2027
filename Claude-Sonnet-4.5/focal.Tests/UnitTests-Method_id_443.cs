using Xunit;

namespace focal.Tests
{
    public class Method_id_443Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPositiveNumberReversesCorrectly() { int input = 123; int expected = 321; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestNegativeNumberReversesCorrectly() { int input = -123; int expected = -321; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestZeroReturnsZero() { int input = 0; int expected = 0; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestSingleDigitPositiveNumberReturnsItself() { int input = 5; int expected = 5; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestSingleDigitNegativeNumberReturnsItself() { int input = -7; int expected = -7; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestNumberWithTrailingZeros() { int input = 1200; int expected = 21; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestNegativeNumberWithTrailingZeros() { int input = -1200; int expected = -21; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestMaxIntValueReturnsZero() { int input = Int32.MaxValue; int expected = 0; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestMinIntValueReturnsZero() { int input = Int32.MinValue; int expected = 0; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestNumberThatWouldOverflowWhenReversedReturnsZero() { int input = 1534236469; int expected = 0; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestNegativeNumberThatWouldOverflowWhenReversedReturnsZero() { int input = -2147483648; int expected = 0; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestNumberJustBelowOverflowThreshold() { int input = 1463847412; int expected = 2147483641; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestNegativeNumberJustAboveUnderflowThreshold() { int input = -1463847412; int expected = -2147483641; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestTwoDigitNumber() { int input = 42; int expected = 24; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] internal void TestThreeDigitNumber() { int input = 789; int expected = 987; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }

    }
}
