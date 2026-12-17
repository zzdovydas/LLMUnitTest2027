using Xunit;

namespace focal.Tests
{
    public class Method_id_236Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueLessThanMaxReturnsEmptyString() { string testValue = "5"; string controlName = "Price"; decimal max = 10m; string result = Method_id_236.IsLessThan(testValue, controlName, max); Assert.Equal(string.Empty, result); }
[Fact] public void TestValueEqualToMaxReturnsErrorMessage() { string testValue = "10"; string controlName = "Price"; decimal max = 10m; string result = Method_id_236.IsLessThan(testValue, controlName, max); Assert.Contains("Price must be less than 10", result); }
[Fact] public void TestValueGreaterThanMaxReturnsErrorMessage() { string testValue = "15"; string controlName = "Price"; decimal max = 10m; string result = Method_id_236.IsLessThan(testValue, controlName, max); Assert.Contains("Price must be less than 10", result); }
[Fact] public void InvalidTestValueThrowsFormatException() { string testValue = "invalid"; string controlName = "Price"; decimal max = 10m; Assert.Throws<FormatException>(() => Method_id_236.IsLessThan(testValue, controlName, max)); }
[Fact] public void NullTestValueReturnsZeroAndCompares() { string testValue = null; string controlName = "Price"; decimal max = 0m; string result = Method_id_236.IsLessThan(testValue, controlName, max); Assert.Contains("Price must be less than 0", result); }

    }
}
