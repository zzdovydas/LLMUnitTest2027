using Xunit;

namespace focal.Tests
{
    public class Method_id_234Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueLessThanMinReturnsErrorMessage() { string testValue = "5"; string controlName = "Quantity"; decimal min = 10m; decimal max = 20m; string result = Method_id_234.IsWithinRange(testValue, controlName, min, max); Assert.Equal("Quantity must be between 10 and 20 per order.\n", result); }
[Fact] public void TestValueGreaterThanMaxReturnsErrorMessage() { string testValue = "25"; string controlName = "Quantity"; decimal min = 10m; decimal max = 20m; string result = Method_id_234.IsWithinRange(testValue, controlName, min, max); Assert.Equal("Quantity must be between 10 and 20 per order.\n", result); }
[Fact] public void TestValueWithinRangeReturnsEmptyString() { string testValue = "15"; string controlName = "Quantity"; decimal min = 10m; decimal max = 20m; string result = Method_id_234.IsWithinRange(testValue, controlName, min, max); Assert.Equal("", result); }
[Fact] public void TestValueEqualToMinReturnsEmptyString() { string testValue = "10"; string controlName = "Quantity"; decimal min = 10m; decimal max = 20m; string result = Method_id_234.IsWithinRange(testValue, controlName, min, max); Assert.Equal("", result); }
[Fact] public void TestValueEqualToMaxReturnsEmptyString() { string testValue = "20"; string controlName = "Quantity"; decimal min = 10m; decimal max = 20m; string result = Method_id_234.IsWithinRange(testValue, controlName, min, max); Assert.Equal("", result); }
[Fact] public void TestInvalidDecimalStringThrowsFormatException() { string testValue = "abc"; string controlName = "Quantity"; decimal min = 10m; decimal max = 20m; Assert.Throws<FormatException>(() => Method_id_234.IsWithinRange(testValue, controlName, min, max)); }
[Fact] public void TestNullDecimalStringReturnsEvaluatedValueAsZero() { string testValue = null; string controlName = "Quantity"; decimal min = 10m; decimal max = 20m; string result = Method_id_234.IsWithinRange(testValue, controlName, min, max); Assert.Equal("Quantity must be between 10 and 20 per order.\n", result); }

    }
}
