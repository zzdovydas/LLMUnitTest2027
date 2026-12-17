using Xunit;

namespace focal.Tests
{
    public class Method_id_359Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPatternFoundAtStart() { var content = "abcdeabc"; var pattern = "abc"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] {0, 5}, result); }
[Fact] public void TestPatternFoundMultipleTimesOverlapping() { var content = "aaa"; var pattern = "aa"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] {0, 1}, result); }
[Fact] public void TestPatternNotFound() { var content = "abcdef"; var pattern = "gh"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Empty(result); }
[Fact] public void TestPatternEqualsContent() { var content = "pattern"; var pattern = "pattern"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] {0}, result); }
[Fact] public void TestPatternLongerThanContentReturnsEmpty() { var content = "short"; var pattern = "toolong"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Empty(result); }
[Fact] public void TestEmptyPatternReturnsMatchForEveryIndex() { var content = "abc"; var pattern = ""; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] {0, 1, 2, 3}, result); }
[Fact] public void TestEmptyContentAndPatternReturnsZeroIndex() { var content = ""; var pattern = ""; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(new int[] {0}, result); }
[Fact] public void TestEmptyContentNonEmptyPatternReturnsEmpty() { var content = ""; var pattern = "abc"; var result = Method_id_359.NaiveSearch(content, pattern); Assert.Empty(result); }

    }
}
