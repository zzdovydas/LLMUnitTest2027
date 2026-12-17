using Xunit;

namespace focal.Tests
{
    public class Method_id_235Tests
    {
        // Generated tests will be inserted below.
        [Xunit.Fact] void TestGreaterValueReturnsEmptyMessage() { string strTestValue = "11"; string strControlName = "Amount"; decimal decMin = 10m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Xunit.Assert.Equal(string.Empty, result); }
[Xunit.Fact] void TestLessValueReturnsValidationMessage() { string strTestValue = "9"; string strControlName = "Amount"; decimal decMin = 10m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Xunit.Assert.Equal("Amount must be greater than 10.\n", result); }
[Xunit.Fact] void TestEqualValueReturnsValidationMessage() { string strTestValue = "10"; string strControlName = "Amount"; decimal decMin = 10m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Xunit.Assert.Equal("Amount must be greater than 10.\n", result); }
[Xunit.Fact] void TestNullValueIsConvertedToZeroAndValidated() { string strTestValue = null; string strControlName = "Amount"; decimal decMin = 0m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Xunit.Assert.Equal("Amount must be greater than 0.\n", result); }
[Xunit.Fact] void TestInvalidValueThrowsFormatException() { Xunit.Assert.Throws<System.FormatException>(() => Method_id_235.IsGreaterThan("not-a-number", "Amount", 10m)); }

    }
}
