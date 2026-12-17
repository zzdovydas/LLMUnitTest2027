using Xunit;

namespace focal.Tests
{
    public class Method_id_461Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { string number = ""; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] public void TestSingleDigitNumberReturnsTrue() { string number = "7"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] public void TestEvenLengthPalindromeReturnsTrue() { string number = "1221"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] public void TestOddLengthPalindromeReturnsTrue() { string number = "121"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] public void TestEvenLengthNonPalindromeReturnsFalse() { string number = "1234"; bool result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] public void TestOddLengthNonPalindromeReturnsFalse() { string number = "12345"; bool result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] public void TestFirstMismatchReturnsFalse() { string number = "987"; bool result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string number = null; Assert.Throws<NullReferenceException>(() => Method_id_461.CheckNumber(number)); }

    }
}
