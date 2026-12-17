using Xunit;

namespace focal.Tests
{
    public class Method_id_236Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueLessThanMaxReturnsEmptyString() { string result = Method_id_236.IsLessThan("5", "Field", 10m); Assert.Equal("", result); }
[Fact] public void TestValueEqualToMaxReturnsMessage() { string result = Method_id_236.IsLessThan("10", "Field", 10m); Assert.Equal("Field must be less than 10.\n", result); }
[Fact] public void TestValueGreaterThanMaxReturnsMessage() { string result = Method_id_236.IsLessThan("15", "Age", 10m); Assert.Equal("Age must be less than 10.\n", result); }
[Fact] public void TestNegativeValueLessThanMaxReturnsEmptyString() { string result = Method_id_236.IsLessThan("-5", "Field", 0m); Assert.Equal("", result); }
[Fact] public void TestInvalidStringThrowsFormatException() { Assert.Throws<FormatException>(() => Method_id_236.IsLessThan("abc", "Field", 10m)); }
[Fact] public void TestNullStringThrowsArgumentNullExceptionOrReturnsZero() { string result = Method_id_236.IsLessThan(null, "Field", 10m); Assert.Equal("", result); }
[Fact] public void TestNullValueWithZeroMaxReturnsMessage() { string result = Method_id_236.IsLessThan(null, "Field", 0m); Assert.Equal("Field must be less than 0.\n", result); }
[Fact] public void TestOverflowThrowsOverflowException() { Assert.Throws<OverflowException>(() => Method_id_236.IsLessThan("999999999999999999999999999999", "Field", 10m)); }

    }
}
