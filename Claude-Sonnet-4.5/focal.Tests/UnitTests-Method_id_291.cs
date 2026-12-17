using Xunit;

namespace focal.Tests
{
    public class Method_id_291Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestSingleCharacterReturnsThatCharacter() { string input = "a"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("a", result); }
[Fact] internal void TestAllUniqueCharactersReturnsAllCharacters() { string input = "abc"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(3, result.Length); Assert.Contains('a', result); Assert.Contains('b', result); Assert.Contains('c', result); }
[Fact] internal void TestDuplicateCharacterNotIncludedInResult() { string input = "aa"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestMixedUniqueAndDuplicateCharacters() { string input = "abca"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(2, result.Length); Assert.Contains('b', result); Assert.Contains('c', result); Assert.DoesNotContain('a', result); }
[Fact] internal void TestCharacterAppearsOnceAtStart() { string input = "abcdef"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(6, result.Length); }
[Fact] internal void TestCharacterAppearsTwiceRemovesIt() { string input = "aabbcc"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestCharacterAppearsThreeTimes() { string input = "aaa"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestComplexStringWithMixedDuplicates() { string input = "abcabc"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestSomeUniqueAndSomeDuplicate() { string input = "aabcd"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(3, result.Length); Assert.Contains('b', result); Assert.Contains('c', result); Assert.Contains('d', result); Assert.DoesNotContain('a', result); }
[Fact] internal void TestWhitespaceCharacters() { string input = "a a"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(1, result.Length); Assert.Contains(' ', result); Assert.DoesNotContain('a', result); }
[Fact] internal void TestSpecialCharacters() { string input = "!@#!@#"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestNumberCharacters() { string input = "12321"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] internal void TestLongStringWithOneUniqueChar() { string input = "aaaab"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("b", result); }
[Fact] internal void TestCharacterFirstUniqueButBecomesNonUnique() { string input = "abcdefga"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(6, result.Length); Assert.DoesNotContain('a', result); Assert.Contains('b', result); Assert.Contains('c', result); Assert.Contains('d', result); Assert.Contains('e', result); Assert.Contains('f', result); Assert.Contains('g', result); }

    }
}
