using Xunit;

namespace focal.Tests
{
    public class Method_id_360Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyTextReturnsEmptyList() { var result = Method_id_360.FindAllOccurrences("", "pattern"); Assert.Empty(result); }
[Fact] internal void TestEmptyPatternReturnsEmptyList() { var result = Method_id_360.FindAllOccurrences("text", ""); Assert.Empty(result); }
[Fact] internal void TestBothEmptyReturnsEmptyList() { var result = Method_id_360.FindAllOccurrences("", ""); Assert.Empty(result); }
[Fact] internal void TestPatternLongerThanTextReturnsEmptyList() { var result = Method_id_360.FindAllOccurrences("ab", "abcdef"); Assert.Empty(result); }
[Fact] internal void TestSingleOccurrenceAtStart() { var result = Method_id_360.FindAllOccurrences("abcdef", "abc"); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] internal void TestSingleOccurrenceAtEnd() { var result = Method_id_360.FindAllOccurrences("abcdef", "def"); Assert.Single(result); Assert.Equal(3, result[0]); }
[Fact] internal void TestSingleOccurrenceInMiddle() { var result = Method_id_360.FindAllOccurrences("abcdef", "cde"); Assert.Single(result); Assert.Equal(2, result[0]); }
[Fact] internal void TestMultipleOccurrencesNonOverlapping() { var result = Method_id_360.FindAllOccurrences("ababab", "ab"); Assert.Equal(3, result.Count); Assert.Equal(0, result[0]); Assert.Equal(2, result[1]); Assert.Equal(4, result[2]); }
[Fact] internal void TestMultipleOccurrencesOverlapping() { var result = Method_id_360.FindAllOccurrences("aaaa", "aa"); Assert.Equal(3, result.Count); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(2, result[2]); }
[Fact] internal void TestNoOccurrences() { var result = Method_id_360.FindAllOccurrences("abcdef", "xyz"); Assert.Empty(result); }
[Fact] internal void TestPatternEqualsText() { var result = Method_id_360.FindAllOccurrences("hello", "hello"); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] internal void TestSingleCharacterPattern() { var result = Method_id_360.FindAllOccurrences("ababa", "a"); Assert.Equal(3, result.Count); Assert.Equal(0, result[0]); Assert.Equal(2, result[1]); Assert.Equal(4, result[2]); }
[Fact] internal void TestSingleCharacterText() { var result = Method_id_360.FindAllOccurrences("a", "a"); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] internal void TestSingleCharacterNoMatch() { var result = Method_id_360.FindAllOccurrences("a", "b"); Assert.Empty(result); }
[Fact] internal void TestRepeatingPattern() { var result = Method_id_360.FindAllOccurrences("abcabcabc", "abc"); Assert.Equal(3, result.Count); Assert.Equal(0, result[0]); Assert.Equal(3, result[1]); Assert.Equal(6, result[2]); }
[Fact] internal void TestPatternWithSpecialCharacters() { var result = Method_id_360.FindAllOccurrences("hello world! hello!", "hello"); Assert.Equal(2, result.Count); Assert.Equal(0, result[0]); Assert.Equal(13, result[1]); }
[Fact] internal void TestLongTextWithSingleOccurrence() { var text = new string('a', 1000) + "pattern" + new string('b', 1000); var result = Method_id_360.FindAllOccurrences(text, "pattern"); Assert.Single(result); Assert.Equal(1000, result[0]); }
[Fact] internal void TestPartialMatchButNoFullMatch() { var result = Method_id_360.FindAllOccurrences("abcabd", "abcabe"); Assert.Empty(result); }
[Fact] internal void TestConsecutivePatterns() { var result = Method_id_360.FindAllOccurrences("aaaa", "aaa"); Assert.Equal(2, result.Count); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); }
[Fact] internal void TestNumericStrings() { var result = Method_id_360.FindAllOccurrences("123123123", "123"); Assert.Equal(3, result.Count); Assert.Equal(0, result[0]); Assert.Equal(3, result[1]); Assert.Equal(6, result[2]); }

    }
}
