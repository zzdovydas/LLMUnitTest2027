using Xunit;

namespace focal.Tests
{
    public class Method_id_275Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidNumericStringReturnsTrue() { string str = "12345"; bool actual = Method_id_275.chechIfNumber(str); Assert.True(actual); }
[Fact] public void TestSingleDigitStringReturnsTrue() { string str = "7"; bool actual = Method_id_275.chechIfNumber(str); Assert.True(actual); }
[Fact] public void TestEmptyStringReturnsTrue() { string str = ""; bool actual = Method_id_275.chechIfNumber(str); Assert.True(actual); }
[Fact] public void TestStringWithAlphabeticalCharacterReturnsFalse() { string str = "123a45"; bool actual = Method_id_275.chechIfNumber(str); Assert.False(actual); }
[Fact] public void TestStringWithSymbolReturnsFalse() { string str = "123.45"; bool actual = Method_id_275.chechIfNumber(str); Assert.False(actual); }
[Fact] public void TestStringWithLeadingNonDigitReturnsFalse() { string str = "-123"; bool actual = Method_id_275.chechIfNumber(str); Assert.False(actual); }
[Fact] public void TestStringWithTrailingNonDigitReturnsFalse() { string str = "123 "; bool actual = Method_id_275.chechIfNumber(str); Assert.False(actual); }
[Fact] public void TestStringWithOnlyNonDigitsReturnsFalse() { string str = "abc!"; bool actual = Method_id_275.chechIfNumber(str); Assert.False(actual); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string str = null; Assert.Throws<NullReferenceException>(() => Method_id_275.chechIfNumber(str)); }

    }
}
