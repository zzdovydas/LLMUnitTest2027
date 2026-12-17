using Xunit;

namespace focal.Tests
{
    public class Method_id_359Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPatternFoundAtBeginning() { string content = "abcdefgh"; string pattern = "abc"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] internal void TestPatternFoundAtEnd() { string content = "abcdefgh"; string pattern = "fgh"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] internal void TestPatternFoundInMiddle() { string content = "abcdefgh"; string pattern = "cde"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Single(result); Assert.Equal(2, result[0]); }
[Fact] internal void TestMultipleOccurrences() { string content = "abababa"; string pattern = "aba"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(3, result.Length); Assert.Equal(0, result[0]); Assert.Equal(2, result[1]); Assert.Equal(4, result[2]); }
[Fact] internal void TestPatternNotFound() { string content = "abcdefgh"; string pattern = "xyz"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Empty(result); }
[Fact] internal void TestEmptyContent() { string content = ""; string pattern = "abc"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Empty(result); }
[Fact] internal void TestEmptyPattern() { string content = "abcdefgh"; string pattern = ""; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(9, result.Length); }
[Fact] internal void TestBothEmpty() { string content = ""; string pattern = ""; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] internal void TestPatternLongerThanContent() { string content = "abc"; string pattern = "abcdef"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Empty(result); }
[Fact] internal void TestPatternEqualsContent() { string content = "abcdef"; string pattern = "abcdef"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] internal void TestSingleCharacterMatch() { string content = "a"; string pattern = "a"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] internal void TestSingleCharacterNoMatch() { string content = "a"; string pattern = "b"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Empty(result); }
[Fact] internal void TestPartialMatchThenMismatch() { string content = "aaab"; string pattern = "aab"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Single(result); Assert.Equal(1, result[0]); }
[Fact] internal void TestOverlappingPatterns() { string content = "aaa"; string pattern = "aa"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(2, result.Length); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); }
[Fact] internal void TestRepeatingCharacters() { string content = "aaaaaaa"; string pattern = "aaa"; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(5, result.Length); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(2, result[2]); Assert.Equal(3, result[3]); Assert.Equal(4, result[4]); }

    }
}
