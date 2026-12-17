using Xunit;

namespace focal.Tests
{
    public class Method_id_236Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestValueLessThanMaximumReturnsEmptyMessage() { var testValue = "5"; var controlName = "Amount"; var maximum = 10m; var expected = ""; var actual = Method_id_236.IsLessThan(testValue, controlName, maximum); Assert.Equal(expected, actual); }
[Fact] void TestValueEqualToMaximumReturnsValidationMessage() { var testValue = "10"; var controlName = "Amount"; var maximum = 10m; var expected = "Amount must be less than 10.\n"; var actual = Method_id_236.IsLessThan(testValue, controlName, maximum); Assert.Equal(expected, actual); }
[Fact] void TestValueGreaterThanMaximumReturnsValidationMessage() { var testValue = "15"; var controlName = "Amount"; var maximum = 10m; var expected = "Amount must be less than 10.\n"; var actual = Method_id_236.IsLessThan(testValue, controlName, maximum); Assert.Equal(expected, actual); }
[Fact] void TestNegativeValueWithNegativeMaximumReturnsEmptyMessageWhenValueIsLess() { var testValue = "-11"; var controlName = "Amount"; var maximum = -10m; var expected = ""; var actual = Method_id_236.IsLessThan(testValue, controlName, maximum); Assert.Equal(expected, actual); }
[Fact] void TestNullControlNameUsesEmptyControlNameInValidationMessage() { string testValue = "10"; string controlName = null; var maximum = 10m; var expected = " must be less than 10.\n"; var actual = Method_id_236.IsLessThan(testValue, controlName, maximum); Assert.Equal(expected, actual); }
[Fact] void TestNullTestValueIsConvertedToZero() { string testValue = null; var controlName = "Amount"; var maximum = 10m; var expected = ""; var actual = Method_id_236.IsLessThan(testValue, controlName, maximum); Assert.Equal(expected, actual); }
[Fact] void TestWhitespaceAroundNumericValueIsAccepted() { var testValue = " 5 "; var controlName = "Amount"; var maximum = 10m; var expected = ""; var actual = Method_id_236.IsLessThan(testValue, controlName, maximum); Assert.Equal(expected, actual); }
[Fact] void TestEmptyTestValueThrowsFormatException() { var testValue = ""; var controlName = "Amount"; var maximum = 10m; Assert.Throws<FormatException>(() => Method_id_236.IsLessThan(testValue, controlName, maximum)); }
[Fact] void TestNonNumericTestValueThrowsFormatException() { var testValue = "not-a-number"; var controlName = "Amount"; var maximum = 10m; Assert.Throws<FormatException>(() => Method_id_236.IsLessThan(testValue, controlName, maximum)); }
[Fact] void TestOutOfRangeTestValueThrowsOverflowException() { var testValue = "79228162514264337593543950336"; var controlName = "Amount"; var maximum = 10m; Assert.Throws<OverflowException>(() => Method_id_236.IsLessThan(testValue, controlName, maximum)); }

    }
}
