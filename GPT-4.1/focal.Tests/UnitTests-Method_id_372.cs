using Xunit;

namespace focal.Tests
{
    public class Method_id_372Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ConvertFraction_WhenSrcNumberIsNull_ReturnsEmptyString() { var result = Method_id_372.ConvertFraction(null, "0123456789", "0123456789", 10); Assert.Equal(string.Empty, result); }
[Fact] public void ConvertFraction_WhenSrcNumberIsEmpty_ReturnsEmptyString() { var result = Method_id_372.ConvertFraction(string.Empty, "0123456789", "0123456789", 10); Assert.Equal(string.Empty, result); }
[Fact] public void ConvertFraction_WhenSrcBaseLengthIsOne_ThrowsException() { Assert.Throws<Exception>(() => Method_id_372.ConvertFraction("1", "0", "012", 5)); }
[Fact] public void ConvertFraction_WhenDstBaseLengthIsOne_ThrowsException() { Assert.Throws<Exception>(() => Method_id_372.ConvertFraction("1", "012", "0", 5)); }
[Fact] public void ConvertFraction_ConvertsFractionFromBase2ToBase10() { var result = Method_id_372.ConvertFraction("1", "01", "0123456789", 5); Assert.Equal("5", result); }
[Fact] public void ConvertFraction_MaxPrecisionLimitsResultLength() { var result = Method_id_372.ConvertFraction("1", "01", "0123456789", 1); Assert.Equal("5", result); }
[Fact] public void ConvertFraction_WhenFractionIsZero_ReturnsEmptyString() { var result = Method_id_372.ConvertFraction("0", "0123456789", "abcdefghijklmnopqrstuvwxyz", 10); Assert.Equal(string.Empty, result); }
[Fact] public void ConvertFraction_ConvertsFractionFromBase10ToBase2() { var result = Method_id_372.ConvertFraction("5", "0123456789", "01", 5); Assert.Equal("1", result); }
[Fact] public void ConvertFraction_MultipleDigitsFraction() { var result = Method_id_372.ConvertFraction("21", "0123456789", "abcdefghijklmnopqrstuvwxyz", 3); Assert.NotNull(result); }

    }
}
