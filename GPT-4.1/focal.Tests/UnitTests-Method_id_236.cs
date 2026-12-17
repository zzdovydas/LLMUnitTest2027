using Xunit;

namespace focal.Tests
{
    public class Method_id_236Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsLessThanValueLessThanMaxReturnsEmptyString() { var result = Method_id_236.IsLessThan("5", "Field", 10m); Assert.Equal("", result); }
[Fact] public void IsLessThanValueEqualToMaxReturnsErrorMessage() { var result = Method_id_236.IsLessThan("10", "Field", 10m); Assert.Equal("Field must be less than 10.\n", result); }
[Fact] public void IsLessThanValueGreaterThanMaxReturnsErrorMessage() { var result = Method_id_236.IsLessThan("15", "MyControl", 10m); Assert.Equal("MyControl must be less than 10.\n", result); }
[Fact] public void IsLessThanValueWithDecimalsJustLessThanMaxReturnsEmptyString() { var result = Method_id_236.IsLessThan("9.99999", "Field", 10m); Assert.Equal("", result); }
[Fact] public void IsLessThanNegativeValueAndNegativeMax() { var result = Method_id_236.IsLessThan("-1", "Field", -0.5m); Assert.Equal("Field must be less than -0.5.\n", result); }
[Fact] public void IsLessThanThrowsFormatExceptionOnInvalidInput() { Assert.Throws<FormatException>(() => Method_id_236.IsLessThan("abc", "SomeField", 5m)); }

    }
}
