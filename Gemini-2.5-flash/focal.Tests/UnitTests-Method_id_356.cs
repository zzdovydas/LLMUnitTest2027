using Xunit;

namespace focal.Tests
{
    public class Method_id_356Tests
    {
        // Generated tests will be inserted below.
[Fact] public void TestFindExactPatternEmptyPatternReturnsZero() { string text = "some text"; string pattern = ""; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestFindExactPatternLongPatternThrowsArgumentException() { string text = "some text"; string pattern = new string('a', 32); var exception = Assert.Throws<ArgumentException>(() => Method_id_356.FindExactPattern(text, pattern)); Assert.Equal("The pattern is longer than 31 characters.", exception.Message); }
[Fact] public void TestFindExactPatternPatternAtBeginning() { string text = "applebananaorange"; string pattern = "apple"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestFindExactPatternPatternInMiddle() { string text = "applebananaorange"; string pattern = "banana"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(5, result); }
[Fact] public void TestFindExactPatternPatternAtEnd() { string text = "applebananaorange"; string pattern = "orange"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(11, result); }
[Fact] public void TestFindExactPatternNoMatchReturnsNegativeOne() { string text = "applebananaorange"; string pattern = "grape"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] public void TestFindExactPatternTextShorterThanPatternNoMatch() { string text = "ab"; string pattern = "abc"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] public void TestFindExactPatternEmptyTextNoMatch() { string text = ""; string pattern = "abc"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] public void TestFindExactPatternSingleCharacterPattern() { string text = "aaaaa"; string pattern = "a"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestFindExactPatternTextAndPatternIdentical() { string text = "teststring"; string pattern = "teststring"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestFindExactPatternMultipleMatchesReturnsFirst() { string text = "ababab"; string pattern = "aba"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestFindExactPatternPatternWithSpecialCharacters() { string text = "!@#$%;"; string pattern = "!@#"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestFindExactPatternPatternWithSpaces() { string text = "hello world"; string pattern = "world"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(6, result); }
[Fact] public void TestFindExactPatternCaseSensitiveNoMatch() { string text = "Hello"; string pattern = "hello"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] public void TestFindExactPatternPatternAtEndOfLongText() { string text = new string('x', 100) + "pattern"; string pattern = "pattern"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(100, result); }
[Fact] public void TestFindExactPatternLongPatternNearLimit() { string text = "abc" + new string('d', 29) + "efg"; string pattern = new string('d', 29); int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(3, result); }
[Fact] public void TestFindExactPatternPatternThatOverlapsItself() { string text = "aaaaa"; string pattern = "aa"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestFindExactPatternNoMatchDifferentCharacters() { string text = "abc"; string pattern = "def"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] public void TestFindExactPatternOneCharacterTextMatchingPattern() { string text = "a"; string pattern = "a"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestFindExactPatternOneCharacterTextNotMatchingPattern() { string text = "a"; string pattern = "b"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }

    }
}
