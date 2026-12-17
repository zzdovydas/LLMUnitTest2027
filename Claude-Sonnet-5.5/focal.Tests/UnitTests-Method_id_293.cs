using Xunit;

namespace focal.Tests
{
    public class Method_id_293Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmpty() { string input = ""; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_293.RemoveDupCharsOp(null)); }
[Fact] public void TestNoDuplicatesReturnsSameString() { string input = "abc"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("abc", result); }
[Fact] public void TestDuplicatesAreRemoved() { string input = "aabbcc"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("abc", result); }
[Fact] public void TestAllSameCharactersReturnsSingleCharacter() { string input = "aaaaa"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("a", result); }
[Fact] public void TestNonAdjacentDuplicatesKeepFirstOccurrence() { string input = "abcabcabc"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("abc", result); }
[Fact] public void TestCaseSensitivity() { string input = "aAaA"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("aA", result); }
[Fact] public void TestSpecialCharactersAndWhitespace() { string input = "a a!!b b"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("a !b", result); }

    }
}
