using Xunit;

namespace focal.Tests
{
    public class Method_id_443Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReversePositiveNumberReturnsReversed() { int input = 123; int expected = 321; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseNegativeNumberReturnsReversed() { int input = -123; int expected = -321; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseZeroReturnsZero() { int input = 0; int expected = 0; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseNegativeEndingWithNineReturnsZero() { int input = -19; int expected = 0; int actual = Method_id_443.Reverse(input); Assert.Equal(expected, actual); }

    }
}
