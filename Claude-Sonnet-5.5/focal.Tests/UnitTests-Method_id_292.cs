using Xunit;

namespace focal.Tests
{
    public class Method_id_292Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_292.FindDupCharsOp(input)); }
[Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterReturnsEmptyString() { string input = "a"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("", result); }
[Fact] public void TestNoDuplicatesReturnsEmptyString() { string input = "abc"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("", result); }
[Fact] public void TestAdjacentDuplicatesReturnsDuplicateChars() { string input = "aabbcc"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("abc", result); }
[Fact] public void TestNonAdjacentDuplicatesReturnsDuplicateChars() { string input = "abcab"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("ab", result); }
[Fact] public void TestRepeatedSameCharacterReturnsSingleChar() { string input = "aaa"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("a", result); }
[Fact] public void TestCaseSensitiveCharactersAreNotDuplicates() { string input = "aA"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("", result); }
[Fact] public void TestDuplicateAtEndOnlyFirstOccurrenceCounted() { string input = "aba"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("a", result); }

    }
}
