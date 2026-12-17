using Xunit;

namespace focal.Tests
{
    public class Method_id_293Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestSingleCharacterReturnsSameCharacter() { string input = "a"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("a", result); }
[Fact] internal void TestNoDuplicatesReturnsSameString() { string input = "abcdef"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("abcdef", result); }
[Fact] internal void TestAllDuplicatesReturnsOneCharacter() { string input = "aaaa"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("a", result); }
[Fact] internal void TestMixedDuplicatesRemovesDuplicates() { string input = "aabbcc"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("abc", result); }
[Fact] internal void TestDuplicatesInMiddleRemovesDuplicates() { string input = "abcabc"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("abc", result); }
[Fact] internal void TestComplexStringWithMultipleDuplicates() { string input = "hello world"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("helo wrd", result); }
[Fact] internal void TestStringWithSpacesPreservesFirstSpace() { string input = "a b a b"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("a b", result); }
[Fact] internal void TestStringWithSpecialCharacters() { string input = "a!b!c!"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("a!bc", result); }
[Fact] internal void TestStringWithNumbers() { string input = "112233"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("123", result); }
[Fact] internal void TestStringWithMixedCaseLetters() { string input = "AaBbCc"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("AaBbCc", result); }
[Fact] internal void TestStringWithSameCaseDuplicates() { string input = "AAaa"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("Aa", result); }
[Fact] internal void TestLongStringWithManyDuplicates() { string input = "aaaabbbbccccdddd"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("abcd", result); }
[Fact] internal void TestStringWithUnicodeCharacters() { string input = "αβγαβγ"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("αβγ", result); }

    }
}
