using Xunit;

namespace focal.Tests
{
    public class Method_id_292Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestSingleCharacterReturnsEmptyString() { string input = "a"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestTwoIdenticalCharactersReturnsThatCharacter() { string input = "aa"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("a", result); }
[Fact] internal void TestTwoDifferentCharactersReturnsEmptyString() { string input = "ab"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestMultipleDuplicateCharactersReturnsAllDuplicates() { string input = "aabbcc"; string result = Method_id_292.FindDupCharsOp(input); Assert.True(result.Contains('a')); Assert.True(result.Contains('b')); Assert.True(result.Contains('c')); Assert.Equal(3, result.Length); }
[Fact] internal void TestStringWithNoDuplicatesReturnsEmptyString() { string input = "abcdef"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestStringWithDuplicatesAtDistanceReturnsThoseCharacters() { string input = "abcabc"; string result = Method_id_292.FindDupCharsOp(input); Assert.True(result.Contains('a')); Assert.True(result.Contains('b')); Assert.True(result.Contains('c')); }
[Fact] internal void TestStringWithMixedDuplicatesReturnsOnlyDuplicates() { string input = "abcdaef"; string result = Method_id_292.FindDupCharsOp(input); Assert.True(result.Contains('a')); Assert.Equal(1, result.Length); }
[Fact] internal void TestStringWithConsecutiveDuplicatesReturnsThoseCharacters() { string input = "aabbccdd"; string result = Method_id_292.FindDupCharsOp(input); Assert.True(result.Contains('a')); Assert.True(result.Contains('b')); Assert.True(result.Contains('c')); Assert.True(result.Contains('d')); }
[Fact] internal void TestStringWithOneDuplicateAtEndReturnsThatCharacter() { string input = "abca"; string result = Method_id_292.FindDupCharsOp(input); Assert.True(result.Contains('a')); }
[Fact] internal void TestStringWithMultipleOccurrencesOfSameCharacterReturnsCharacterOnce() { string input = "aaaa"; string result = Method_id_292.FindDupCharsOp(input); Assert.Equal("a", result); }
[Fact] internal void TestStringWithSpecialCharactersHandlesDuplicates() { string input = "!@#!@#"; string result = Method_id_292.FindDupCharsOp(input); Assert.True(result.Contains('!')); Assert.True(result.Contains('@')); Assert.True(result.Contains('#')); }
[Fact] internal void TestStringWithSpacesHandlesDuplicates() { string input = "a b a b"; string result = Method_id_292.FindDupCharsOp(input); Assert.True(result.Contains('a')); Assert.True(result.Contains(' ')); Assert.True(result.Contains('b')); }

    }
}
