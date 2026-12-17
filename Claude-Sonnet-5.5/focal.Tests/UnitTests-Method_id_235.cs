using Xunit;

namespace focal.Tests
{
    public class Method_id_235Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueLessThanMinReturnsMessage() { string result = Method_id_235.IsGreaterThan("5", "Age", 10m); Assert.Equal("Age must be greater than 10.\n", result); }
[Fact] public void TestValueEqualToMinReturnsMessage() { string result = Method_id_235.IsGreaterThan("10", "Age", 10m); Assert.Equal("Age must be greater than 10.\n", result); }
[Fact] public void TestValueGreaterThanMinReturnsEmptyString() { string result = Method_id_235.IsGreaterThan("15", "Age", 10m); Assert.Equal("", result); }
[Fact] public void TestDecimalMinIncludedInMessage() { string result = Method_id_235.IsGreaterThan("1.5", "Price", 2.5m); Assert.Equal("Price must be greater than " + 2.5m + ".\n", result); }
[Fact] public void TestNegativeValuesGreaterThanMinReturnsEmptyString() { string result = Method_id_235.IsGreaterThan("-1", "Temp", -5m); Assert.Equal("", result); }
[Fact] public void TestInvalidStringThrowsFormatException() { Assert.Throws<FormatException>(() => Method_id_235.IsGreaterThan("abc", "Field", 1m)); }
[Fact] public void TestNullStringThrowsNoExceptionAndTreatsAsZero() { string result = Method_id_235.IsGreaterThan(null, "Field", 1m); Assert.Equal("Field must be greater than " + 1m + ".\n", result); }

    }
}
