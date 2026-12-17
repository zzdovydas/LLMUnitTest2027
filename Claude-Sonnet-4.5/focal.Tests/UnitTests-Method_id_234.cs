using Xunit;

namespace focal.Tests
{
    public class Method_id_234Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestValueWithinRangeReturnsEmptyString() { string strTestValue = "50"; string strControlName = "TestControl"; decimal decMin = 0m; decimal decMax = 100m; string result = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal("", result); }
[Fact] internal void TestValueAtMinimumBoundaryReturnsEmptyString() { string strTestValue = "0"; string strControlName = "TestControl"; decimal decMin = 0m; decimal decMax = 100m; string result = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal("", result); }
[Fact] internal void TestValueAtMaximumBoundaryReturnsEmptyString() { string strTestValue = "100"; string strControlName = "TestControl"; decimal decMin = 0m; decimal decMax = 100m; string result = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal("", result); }
[Fact] internal void TestValueBelowMinimumReturnsErrorMessage() { string strTestValue = "-1"; string strControlName = "TestControl"; decimal decMin = 0m; decimal decMax = 100m; string result = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal("TestControl must be between 0 and 100 per order.\n", result); }
[Fact] internal void TestValueAboveMaximumReturnsErrorMessage() { string strTestValue = "101"; string strControlName = "TestControl"; decimal decMin = 0m; decimal decMax = 100m; string result = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal("TestControl must be between 0 and 100 per order.\n", result); }
[Fact] internal void TestNegativeRangeValueWithinReturnsEmptyString() { string strTestValue = "-50"; string strControlName = "NegativeControl"; decimal decMin = -100m; decimal decMax = -10m; string result = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal("", result); }
[Fact] internal void TestNegativeRangeValueBelowMinimumReturnsErrorMessage() { string strTestValue = "-101"; string strControlName = "NegativeControl"; decimal decMin = -100m; decimal decMax = -10m; string result = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal("NegativeControl must be between -100 and -10 per order.\n", result); }
[Fact] internal void TestDecimalValueWithinRangeReturnsEmptyString() { string strTestValue = "50.5"; string strControlName = "DecimalControl"; decimal decMin = 0m; decimal decMax = 100m; string result = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal("", result); }
[Fact] internal void TestDecimalValueBelowMinimumReturnsErrorMessage() { string strTestValue = "0.01"; string strControlName = "DecimalControl"; decimal decMin = 0.1m; decimal decMax = 100m; string result = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal("DecimalControl must be between 0.1 and 100 per order.\n", result); }
[Fact] internal void TestZeroValueInRangeReturnsEmptyString() { string strTestValue = "0"; string strControlName = "ZeroControl"; decimal decMin = -10m; decimal decMax = 10m; string result = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal("", result); }
[Fact] internal void TestInvalidStringThrowsFormatException() { string strTestValue = "invalid"; string strControlName = "TestControl"; decimal decMin = 0m; decimal decMax = 100m; Assert.Throws<FormatException>(() => Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax)); }
[Fact] internal void TestNullStringThrowsArgumentNullException() { string strTestValue = null; string strControlName = "TestControl"; decimal decMin = 0m; decimal decMax = 100m; Assert.Throws<ArgumentNullException>(() => Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax)); }

    }
}
