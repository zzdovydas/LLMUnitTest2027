using Xunit;

namespace focal.Tests
{
    public class Method_id_236Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueLessThanMaxReturnsEmptyString() { string strTestValue = "5"; string strControlName = "TestControl"; decimal decMax = 10m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("", result); }
[Fact] public void TestValueEqualToMaxReturnsErrorMessage() { string strTestValue = "10"; string strControlName = "TestControl"; decimal decMax = 10m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("TestControl must be less than 10.\n", result); }
[Fact] public void TestValueGreaterThanMaxReturnsErrorMessage() { string strTestValue = "15"; string strControlName = "TestControl"; decimal decMax = 10m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("TestControl must be less than 10.\n", result); }
[Fact] public void TestNegativeValueLessThanMaxReturnsEmptyString() { string strTestValue = "-5"; string strControlName = "TestControl"; decimal decMax = 0m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("", result); }
[Fact] public void TestZeroValueLessThanMaxReturnsEmptyString() { string strTestValue = "0"; string strControlName = "TestControl"; decimal decMax = 1m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("", result); }
[Fact] public void TestDecimalValueLessThanMaxReturnsEmptyString() { string strTestValue = "9.99"; string strControlName = "TestControl"; decimal decMax = 10m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("", result); }
[Fact] public void TestDecimalValueEqualToMaxReturnsErrorMessage() { string strTestValue = "10.00"; string strControlName = "TestControl"; decimal decMax = 10.00m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("TestControl must be less than 10.00.\n", result); }
[Fact] public void TestLargeValueGreaterThanMaxReturnsErrorMessage() { string strTestValue = "1000000"; string strControlName = "Amount"; decimal decMax = 999999m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("Amount must be less than 999999.\n", result); }
[Fact] public void TestEmptyControlNameReturnsErrorMessageWithEmptyName() { string strTestValue = "15"; string strControlName = ""; decimal decMax = 10m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal(" must be less than 10.\n", result); }
[Fact] public void TestNegativeMaxWithSmallerValueReturnsEmptyString() { string strTestValue = "-15"; string strControlName = "TestControl"; decimal decMax = -10m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("", result); }
[Fact] public void TestNegativeMaxWithEqualValueReturnsErrorMessage() { string strTestValue = "-10"; string strControlName = "TestControl"; decimal decMax = -10m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("TestControl must be less than -10.\n", result); }
[Fact] public void TestValueJustBelowMaxReturnsEmptyString() { string strTestValue = "9.9999999"; string strControlName = "TestControl"; decimal decMax = 10m; string result = Method_id_236.IsLessThan(strTestValue, strControlName, decMax); Assert.Equal("", result); }

    }
}
