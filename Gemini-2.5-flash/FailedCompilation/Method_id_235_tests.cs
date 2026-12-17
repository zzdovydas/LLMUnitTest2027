using Xunit;

namespace focal.Tests
{
    public class Method_id_235Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsGreaterThanReturnsMessageWhenTestValueIsLessThanMin() { string strTestValue = "10"; string strControlName = "Age"; decimal decMin = 20M; string expected = "Age must be greater than 20.\n"; string actual = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal(expected, actual); }
[Fact] public void IsGreaterThanReturnsMessageWhenTestValueIsEqualToMin() { string strTestValue = "20"; string strControlName = "Price"; decimal decMin = 20M; string expected = "Price must be greater than 20.\n"; string actual = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal(expected, actual); }
[Fact] public void IsGreaterThanReturnsEmptyStringWhenTestValueIsGreaterThanMin() { string strTestValue = "30"; string strControlName = "Quantity"; decimal decMin = 20M; string expected = ""; string actual = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal(expected, actual); }
[Fact] public void IsGreaterThanHandlesNegativeNumbersCorrectly() { string strTestValue = "-5"; string strControlName = "Temperature"; decimal decMin = 0M; string expected = "Temperature must be greater than 0.\n"; string actual = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal(expected, actual); }
[Fact] public void IsGreaterThanHandlesDecimalValuesCorrectly() { string strTestValue = "15.5"; string strControlName = "Height"; decimal decMin = 16.0M; string expected = "Height must be greater than 16.\n"; string actual = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal(expected, actual); }
[Fact] public void IsGreaterThanThrowsFormatExceptionForInvalidTestValue() { string strTestValue = "abc"; string strControlName = "Value"; decimal decMin = 10M; Assert.Throws<System.FormatException>(() => Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin)); }
[Fact] public void IsGreaterThanHandlesLargeNumbersTestValueGreaterThanMin() { string strTestValue = "100000000000000000000000000000"; string strControlName = "Balance"; decimal decMin = 99999999999999999999999999999M; string expected = ""; string actual = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal(expected, actual); }
[Fact] public void IsGreaterThanHandlesLargeNumbersTestValueLessThanMin() { string strTestValue = "999999999999999999999999999999"; string strControlName = "Balance"; decimal decMin = 1000000000000000000000000000000M; string expected = "Balance must be greater than 1000000000000000000000000000000.\n"; string actual = Method_id_235.IsGreaterThan(strTestValue, strControlName, decMin); Assert.Equal(expected, actual); }

    }
}
