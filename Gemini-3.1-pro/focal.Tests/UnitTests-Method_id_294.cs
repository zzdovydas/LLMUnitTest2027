using Xunit;

namespace focal.Tests
{
    public class Method_id_294Tests
    {
        // Generated tests will be inserted below.
        [Fact] void ReverseStringOpNormalStringReturnsReversedString() { string input = "hello"; string result = Method_id_294.ReverseStringOp(input); Assert.Equal("olleh", result); }
[Fact] void ReverseStringOpEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_294.ReverseStringOp(input); Assert.Equal("", result); }
[Fact] void ReverseStringOpNullStringThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_294.ReverseStringOp(input)); }
[Fact] void ReverseStringOpSingleCharacterReturnsSameCharacter() { string input = "a"; string result = Method_id_294.ReverseStringOp(input); Assert.Equal("a", result); }
[Fact] void ReverseStringOpPalindromeReturnsSameString() { string input = "racecar"; string result = Method_id_294.ReverseStringOp(input); Assert.Equal("racecar", result); }

    }
}
