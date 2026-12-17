using Xunit;

namespace focal.Tests
{
    public class Method_id_235Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsGreaterThanReturnsMessageWhenValueIsLessThanOrEqualToMin() { var result = Method_id_235.IsGreaterThan("5", "Control", 10); Assert.Equal("Control must be greater than 10.\n", result); }
[Fact] public void IsGreaterThanReturnsEmptyStringWhenValueIsGreaterThanMin() { var result = Method_id_235.IsGreaterThan("15", "Control", 10); Assert.Equal(string.Empty, result); }
[Fact] public void IsGreaterThanHandlesMinBoundaryReturnsEmptyString() { var result = Method_id_235.IsGreaterThan("10.0001", "Control", 10); Assert.Equal(string.Empty, result); }
[Fact] public void IsGreaterThanHandlesExactMinReturnsMessage() { var result = Method_id_235.IsGreaterThan("10", "Control", 10); Assert.Equal("Control must be greater than 10.\n", result); }
[Fact] public void IsGreaterThanThrowsFormatExceptionForNonNumericInput() { Assert.Throws<FormatException>(() => Method_id_235.IsGreaterThan("abc", "Control", 10)); }
[Fact] public void IsGreaterThanThrowsArgumentNullExceptionForNullInput() { Assert.Throws<ArgumentNullException>(() => Method_id_235.IsGreaterThan(null, "Control", 10)); }

    }
}
