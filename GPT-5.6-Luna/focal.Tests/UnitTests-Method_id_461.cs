using Xunit;

namespace focal.Tests
{
    public class Method_id_461Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyStringReturnsTrue() { var number = ""; var result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] void TestSingleCharacterReturnsTrue() { var number = "7"; var result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] void TestEvenLengthPalindromeReturnsTrue() { var number = "1221"; var result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] void TestOddLengthPalindromeReturnsTrue() { var number = "racecar"; var result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] void TestFirstComparedCharactersDifferReturnsFalse() { var number = "1231"; var result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] void TestLaterComparedCharactersDifferReturnsFalse() { var number = "abca"; var result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] void TestNullNumberThrowsNullReferenceException() { Assert.Throws<System.NullReferenceException>(() => Method_id_461.CheckNumber(null)); }

    }
}
