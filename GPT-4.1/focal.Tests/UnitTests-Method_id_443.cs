using Xunit;

namespace focal.Tests
{
    public class Method_id_443Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ReversePositiveNumberReturnsReversed() { int input = 12345; int expected = 54321; int result = Method_id_443.Reverse(input); Assert.Equal(expected, result); }
[Fact] public void ReverseNegativeNumberReturnsReversed() { int input = -12345; int expected = -54321; int result = Method_id_443.Reverse(input); Assert.Equal(expected, result); }
[Fact] public void ReverseZeroReturnsZero() { int input = 0; int expected = 0; int result = Method_id_443.Reverse(input); Assert.Equal(expected, result); }
[Fact] public void ReverseMaxIntReturnsZeroIfOverflow() { int input = int.MaxValue; int result = Method_id_443.Reverse(input); Assert.Equal(0, result); }
[Fact] public void ReverseMinIntReturnsZeroIfOverflow() { int input = int.MinValue; int result = Method_id_443.Reverse(input); Assert.Equal(0, result); }
[Fact] public void ReverseNumberEndingWithZeroReversesCorrectly() { int input = 1200; int expected = 21; int result = Method_id_443.Reverse(input); Assert.Equal(expected, result); }

    }
}
