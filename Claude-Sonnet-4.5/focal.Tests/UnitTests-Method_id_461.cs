using Xunit;

namespace focal.Tests
{
    public class Method_id_461Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPalindromeOddLengthReturnsTrue() { string number = "12321"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestPalindromeEvenLengthReturnsTrue() { string number = "1221"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestSingleCharacterReturnsTrue() { string number = "5"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestEmptyStringReturnsTrue() { string number = ""; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestNonPalindromeReturnsFalse() { string number = "12345"; bool result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestTwoCharactersNotMatchingReturnsFalse() { string number = "12"; bool result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestTwoCharactersMatchingReturnsTrue() { string number = "11"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestLongPalindromeReturnsTrue() { string number = "123454321"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestLongNonPalindromeReturnsFalse() { string number = "123456789"; bool result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestFirstAndLastDifferReturnsFalse() { string number = "123421"; bool result = Method_id_461.CheckNumber(number); Assert.False(result); }

    }
}
