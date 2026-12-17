using Xunit;

namespace focal.Tests
{
    public class Method_id_236Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void IsLessThanReturnsEmptyStringWhenValueIsLessThanMax(){decimal testValue = 10m;decimal maxValue = 20m;string controlName = "TestControl";string strTestValue = testValue.ToString();string expected = "";string actual = Method_id_236.IsLessThan(strTestValue, controlName, maxValue);Assert.Equal(expected, actual);}
[Fact]public void IsLessThanReturnsErrorMessageWhenValueIsEqualToMax(){decimal testValue = 20m;decimal maxValue = 20m;string controlName = "TestControl";string strTestValue = testValue.ToString();string expected = controlName + " must be less than " + maxValue + ".\n";string actual = Method_id_236.IsLessThan(strTestValue, controlName, maxValue);Assert.Equal(expected, actual);}
[Fact]public void IsLessThanReturnsErrorMessageWhenValueIsGreaterThanMax(){decimal testValue = 30m;decimal maxValue = 20m;string controlName = "TestControl";string strTestValue = testValue.ToString();string expected = controlName + " must be less than " + maxValue + ".\n";string actual = Method_id_236.IsLessThan(strTestValue, controlName, maxValue);Assert.Equal(expected, actual);}
[Fact]public void IsLessThanHandlesEmptyControlNameWhenValueIsGreaterThanMax(){decimal testValue = 30m;decimal maxValue = 20m;string controlName = "";string strTestValue = testValue.ToString();string expected = controlName + " must be less than " + maxValue + ".\n";string actual = Method_id_236.IsLessThan(strTestValue, controlName, maxValue);Assert.Equal(expected, actual);}
[Fact]public void IsLessThanHandlesNegativeValuesWhenValueIsLessThanMax(){decimal testValue = -20m;decimal maxValue = -10m;string controlName = "NegativeControl";string strTestValue = testValue.ToString();string expected = "";string actual = Method_id_236.IsLessThan(strTestValue, controlName, maxValue);Assert.Equal(expected, actual);}
[Fact]public void IsLessThanHandlesNegativeValuesWhenValueIsGreaterThanMax(){decimal testValue = -5m;decimal maxValue = -10m;string controlName = "NegativeControl";string strTestValue = testValue.ToString();string expected = controlName + " must be less than " + maxValue + ".\n";string actual = Method_id_236.IsLessThan(strTestValue, controlName, maxValue);Assert.Equal(expected, actual);}
[Fact]public void IsLessThanHandlesZeroMaxWhenValueIsGreaterThanZero(){decimal testValue = 5m;decimal maxValue = 0m;string controlName = "ZeroMaxControl";string strTestValue = testValue.ToString();string expected = controlName + " must be less than " + maxValue + ".\n";string actual = Method_id_236.IsLessThan(strTestValue, controlName, maxValue);Assert.Equal(expected, actual);}
[Fact]public void IsLessThanHandlesZeroMaxWhenValueIsLessThanZero(){decimal testValue = -5m;decimal maxValue = 0m;string controlName = "ZeroMaxControl";string strTestValue = testValue.ToString();string expected = "";string actual = Method_id_236.IsLessThan(strTestValue, controlName, maxValue);Assert.Equal(expected, actual);}
[Fact]public void IsLessThanHandlesZeroMaxWhenValueIsZero(){decimal testValue = 0m;decimal maxValue = 0m;string controlName = "ZeroMaxControl";string strTestValue = testValue.ToString();string expected = controlName + " must be less than " + maxValue + ".\n";string actual = Method_id_236.IsLessThan(strTestValue, controlName, maxValue);Assert.Equal(expected, actual);}
[Fact]public void IsLessThanThrowsFormatExceptionForInvalidTestValue(){string strTestValue = "notANumber";string controlName = "InvalidInput";decimal maxValue = 10m;Assert.Throws<FormatException>(() => Method_id_236.IsLessThan(strTestValue, controlName, maxValue));}
[Fact]public void IsLessThanThrowsOverflowExceptionForTooLargeTestValue(){string strTestValue = (decimal.MaxValue + 1m).ToString();string controlName = "OverflowInput";decimal maxValue = 10m;Assert.Throws<OverflowException>(() => Method_id_236.IsLessThan(strTestValue, controlName, maxValue));}
[Fact]public void IsLessThanThrowsArgumentNullExceptionForNullTestValue(){string strTestValue = null;string controlName = "NullInput";decimal maxValue = 10m;Assert.Throws<ArgumentNullException>(() => Method_id_236.IsLessThan(strTestValue, controlName, maxValue));}

    }
}
