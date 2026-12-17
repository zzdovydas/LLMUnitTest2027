using Xunit;

namespace focal.Tests
{
    public class Method_id_443Tests
    {
        // Generated tests will be inserted below.
        [Fact] void ReverseZeroReturnsZero() { var input = 0; var actual = Method_id_443.Reverse(input); Assert.Equal(0, actual); }
[Fact] void ReversePositiveNumberReturnsReversedNumber() { var input = 123; var actual = Method_id_443.Reverse(input); Assert.Equal(321, actual); }
[Fact] void ReverseNegativeNumberReturnsReversedNumber() { var input = -123; var actual = Method_id_443.Reverse(input); Assert.Equal(-321, actual); }
[Fact] void ReverseNumberWithTrailingZeroOmitsTrailingZeroAfterReversal() { var input = 120; var actual = Method_id_443.Reverse(input); Assert.Equal(21, actual); }
[Fact] void ReverseNegativeSingleDigitEndingInNineReturnsZero() { var input = -9; var actual = Method_id_443.Reverse(input); Assert.Equal(0, actual); }
[Fact] void ReverseMaximumIntegerHandlesBoundaryValue() { var input = int.MaxValue; var actual = Method_id_443.Reverse(input); Assert.Equal(-1126087180, actual); }
[Fact] void ReverseMinimumIntegerHandlesBoundaryValue() { var input = int.MinValue; var actual = Method_id_443.Reverse(input); Assert.Equal(126087180, actual); }

    }
}
