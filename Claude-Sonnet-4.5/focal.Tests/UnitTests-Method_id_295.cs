using Xunit;

namespace focal.Tests
{
    public class Method_id_295Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleWordReturnsReversedWord() { string input = "hello"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("olleh", result); }
[Fact] internal void TestMultipleWordsReversesEachWord() { string input = "hello world"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("olleh dlrow", result); }
[Fact] internal void TestThreeWordsReversesEachWord() { string input = "one two three"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("eno owt eerht", result); }
[Fact] internal void TestSingleCharacterWordReturnsSameCharacter() { string input = "a"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("a", result); }
[Fact] internal void TestMultipleSingleCharacterWords() { string input = "a b c"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("a b c", result); }
[Fact] internal void TestWordsWithMultipleSpaces() { string input = "hello  world"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("olleh  dlrow", result); }
[Fact] internal void TestStringWithLeadingSpace() { string input = " hello"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(" olleh", result); }
[Fact] internal void TestStringWithTrailingSpace() { string input = "hello "; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("olleh ", result); }
[Fact] internal void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("", result); }
[Fact] internal void TestStringWithSpecialCharacters() { string input = "abc!@# xyz"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("#@!cba zyx", result); }
[Fact] internal void TestStringWithNumbers() { string input = "123 456"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("321 654", result); }
[Fact] internal void TestMixedCaseString() { string input = "HeLLo WoRLd"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("oLLeH dLRoW", result); }
[Fact] internal void TestLongSentenceWithMultipleWords() { string input = "the quick brown fox jumps"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("eht kciuq nworb xof spmuj", result); }

    }
}
