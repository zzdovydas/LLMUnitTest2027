using Xunit;

namespace focal.Tests
{
    public class Method_id_461Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPalindromeOddLengthReturnsTrue() { string number = "12321"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] public void TestPalindromeEvenLengthReturnsTrue() { string number = "1221"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] public void TestNonPalindromeOuterDifferenceReturnsFalse() { string number = "1234"; bool result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] public void TestNonPalindromeInnerDifferenceReturnsFalse() { string number = "12453"; bool result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsTrue() { string number = ""; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string number = "7"; bool result = Method_id_461.CheckNumber(number); Assert.True(result); }
[Fact] public void TestTwoDifferentCharactersReturnsFalse() { string number = "12"; bool result = Method_id_461.CheckNumber(number); Assert.False(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_461.CheckNumber(null)); }

    }
}
