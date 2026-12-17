using Xunit;

namespace focal.Tests
{
    public class Method_id_275Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyStringReturnsTrue() { var input = string.Empty; var result = Method_id_275.chechIfNumber(input); Assert.True(result); }
[Fact] void TestDigitsReturnsTrue() { var input = "0123456789"; var result = Method_id_275.chechIfNumber(input); Assert.True(result); }
[Fact] void TestNonDigitAtBeginningReturnsFalse() { var input = "a123"; var result = Method_id_275.chechIfNumber(input); Assert.False(result); }
[Fact] void TestNonDigitInMiddleReturnsFalse() { var input = "12a34"; var result = Method_id_275.chechIfNumber(input); Assert.False(result); }
[Fact] void TestNonDigitAtEndReturnsFalse() { var input = "123a"; var result = Method_id_275.chechIfNumber(input); Assert.False(result); }
[Fact] void TestCharacterBelowDigitRangeReturnsFalse() { var input = "/123"; var result = Method_id_275.chechIfNumber(input); Assert.False(result); }
[Fact] void TestCharacterAboveDigitRangeReturnsFalse() { var input = ":123"; var result = Method_id_275.chechIfNumber(input); Assert.False(result); }
[Fact] void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_275.chechIfNumber(input)); }

    }
}
