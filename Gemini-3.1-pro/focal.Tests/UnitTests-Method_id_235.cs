using Xunit;

namespace focal.Tests
{
    public class Method_id_235Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIsGreaterThanWhenValueIsGreaterReturnsEmptyString() { string strTestValue = "15"; string strControlName = "Age"; decimal decMin = 10m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal(string.Empty, result); }
[Fact] public void TestIsGreaterThanWhenValueIsEqualReturnsErrorMessage() { string strTestValue = "10"; string strControlName = "Age"; decimal decMin = 10m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal("Age must be greater than 10.\n", result); }
[Fact] public void TestIsGreaterThanWhenValueIsLessReturnsErrorMessage() { string strTestValue = "5"; string strControlName = "Age"; decimal decMin = 10m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal("Age must be greater than 10.\n", result); }
[Fact] public void TestIsGreaterThanWhenValueIsInvalidThrowsFormatException() { string strTestValue = "invalid"; string strControlName = "Age"; decimal decMin = 10m; Assert.Throws<FormatException>(() => Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin)); }
[Fact] public void TestIsGreaterThanWhenValueIsNullReturnsErrorMessageIfMinIsGreaterThanZero() { string strTestValue = null; string strControlName = "Age"; decimal decMin = 1m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal("Age must be greater than 1.\n", result); }

    }
}
