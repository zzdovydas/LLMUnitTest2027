using Xunit;

namespace focal.Tests
{
    public class Method_id_235Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueGreaterThanMinReturnsEmptyString() { string strTestValue = "100"; string strControlName = "TestControl"; decimal decMin = 50m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal("", result); }
[Fact] public void TestValueEqualToMinReturnsErrorMessage() { string strTestValue = "50"; string strControlName = "TestControl"; decimal decMin = 50m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal("TestControl must be greater than 50.\n", result); }
[Fact] public void TestValueLessThanMinReturnsErrorMessage() { string strTestValue = "30"; string strControlName = "TestControl"; decimal decMin = 50m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal("TestControl must be greater than 50.\n", result); }
[Fact] public void TestNegativeValueLessThanNegativeMinReturnsErrorMessage() { string strTestValue = "-100"; string strControlName = "TestControl"; decimal decMin = -50m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal("TestControl must be greater than -50.\n", result); }
[Fact] public void TestZeroValueGreaterThanNegativeMinReturnsEmptyString() { string strTestValue = "0"; string strControlName = "TestControl"; decimal decMin = -10m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal("", result); }
[Fact] public void TestDecimalValueGreaterThanMinReturnsEmptyString() { string strTestValue = "50.5"; string strControlName = "TestControl"; decimal decMin = 50m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal("", result); }
[Fact] public void TestDecimalValueEqualToMinReturnsErrorMessage() { string strTestValue = "50.0"; string strControlName = "TestControl"; decimal decMin = 50.0m; string result = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal("TestControl must be greater than 50.0.\n", result); }
[Fact] public void TestInvalidStringThrowsFormatException() { string strTestValue = "invalid"; string strControlName = "TestControl"; decimal decMin = 50m; Assert.Throws<FormatException>(() => Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin)); }

    }
}
