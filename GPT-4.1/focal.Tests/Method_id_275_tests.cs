using Xunit;

namespace focal.Tests
{
    public class Method_id_275Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { var result = Method_id_275.chechIfNumber(""); Assert.True(result); }
[Fact] public void TestAllDigitStringReturnsTrue() { var result = Method_id_275.chechIfNumber("1234567890"); Assert.True(result); }
[Fact] public void TestStringWithNonDigitAtStartReturnsFalse() { var result = Method_id_275.chechIfNumber("a1234"); Assert.False(result); }
[Fact] public void TestStringWithNonDigitInMiddleReturnsFalse() { var result = Method_id_275.chechIfNumber("123a456"); Assert.False(result); }
[Fact] public void TestStringWithNonDigitAtEndReturnsFalse() { var result = Method_id_275.chechIfNumber("1234a"); Assert.False(result); }
[Fact] public void TestStringWithAllNonDigitsReturnsFalse() { var result = Method_id_275.chechIfNumber("abcdef"); Assert.False(result); }
[Fact] public void TestStringWithDigitAndSpecialCharacterReturnsFalse() { var result = Method_id_275.chechIfNumber("12#34"); Assert.False(result); }

    }
}
