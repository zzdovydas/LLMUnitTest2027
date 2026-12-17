using Xunit;

namespace focal.Tests
{
    public class Method_id_359Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPatternFoundAtMultipleIndices() { var content = "abcabc"; var pattern = "abc"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] { 0, 3 }, result); }
[Fact] public void TestPatternNotFoundReturnsEmpty() { var content = "abcdef"; var pattern = "xyz"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Empty(result); }
[Fact] public void TestPatternLongerThanContentReturnsEmpty() { var content = "ab"; var pattern = "abcd"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Empty(result); }
[Fact] public void TestEmptyPatternMatchesEveryPosition() { var content = "abc"; var pattern = ""; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] { 0, 1, 2, 3 }, result); }
[Fact] public void TestEmptyContentAndEmptyPatternReturnsSingleIndex() { var content = ""; var pattern = ""; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestEmptyContentWithNonEmptyPatternReturnsEmpty() { var content = ""; var pattern = "a"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Empty(result); }
[Fact] public void TestOverlappingMatches() { var content = "aaaa"; var pattern = "aa"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] { 0, 1, 2 }, result); }
[Fact] public void TestPartialMatchThenMismatch() { var content = "ababac"; var pattern = "abac"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] { 2 }, result); }
[Fact] public void TestPatternEqualsContent() { var content = "hello"; var pattern = "hello"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestNullContentThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_359.NaiveSearch(null, "a")); }
[Fact] public void TestNullPatternThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_359.NaiveSearch("abc", null)); }

    }
}
