using Xunit;

namespace focal.Tests
{
    public class Method_id_359Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPatternFoundMultipleTimes() { Arrange: string content = "ababab"; string pattern = "ab"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 0, 2, 4 }, result); }
[Fact] public void TestPatternFoundAtBeginning() { Arrange: string content = "abcdef"; string pattern = "abc"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestPatternFoundAtEnd() { Arrange: string content = "abcdef"; string pattern = "def"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 3 }, result); }
[Fact] public void TestPatternFoundInMiddle() { Arrange: string content = "abcdef"; string pattern = "cd"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 2 }, result); }
[Fact] public void TestPatternNotFound() { Arrange: string content = "abcdef"; string pattern = "xyz"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Empty(result); }
[Fact] public void TestEmptyContent() { Arrange: string content = ""; string pattern = "abc"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Empty(result); }
[Fact] public void TestEmptyPattern() { Arrange: string content = "abc"; string pattern = ""; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 0, 1, 2, 3 }, result); }
[Fact] public void TestEmptyContentAndEmptyPattern() { Arrange: string content = ""; string pattern = ""; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestContentShorterThanPattern() { Arrange: string content = "abc"; string pattern = "abcd"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Empty(result); }
[Fact] public void TestContentAndPatternAreSame() { Arrange: string content = "test"; string pattern = "test"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestSingleCharacterPattern() { Arrange: string content = "aaaaa"; string pattern = "a"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 0, 1, 2, 3, 4 }, result); }
[Fact] public void TestSingleCharacterContent() { Arrange: string content = "a"; string pattern = "a"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestPatternRepeatedInContent() { Arrange: string content = "aaaaaa"; string pattern = "aa"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 0, 1, 2, 3, 4 }, result); }
[Fact] public void TestPartialMatchNoFullMatch() { Arrange: string content = "abcde"; string pattern = "abx"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Empty(result); }
[Fact] public void TestContentWithMixedCharacters() { Arrange: string content = "Hello-World-123!"; string pattern = "World"; Act: int[] result = Method_id_359.NaiveSearch(content, pattern); Assert: Assert.Equal(new int[] { 6 }, result); }
[Fact] public void TestNullContentThrowsNullReferenceException() { Arrange: string content = null; string pattern = "abc"; Assert: Assert.Throws<NullReferenceException>(() => Method_id_359.NaiveSearch(content, pattern)); }
[Fact] public void TestNullPatternThrowsNullReferenceException() { Arrange: string content = "abc"; string pattern = null; Assert: Assert.Throws<NullReferenceException>(() => Method_id_359.NaiveSearch(content, pattern)); }

    }
}
