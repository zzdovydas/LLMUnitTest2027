using Xunit;

namespace focal.Tests
{
    public class Method_id_359Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMultipleMatchesOverlapping() { string content = "aaaa"; string pattern = "aa"; int[] expected = new int[] { 0, 1, 2 }; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(expected, result); }
[Fact] public void TestNoMatches() { string content = "abcde"; string pattern = "z"; int[] expected = new int[0]; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(expected, result); }
[Fact] public void TestPatternLongerThanContent() { string content = "a"; string pattern = "aa"; int[] expected = new int[0]; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(expected, result); }
[Fact] public void TestEmptyPattern() { string content = "abc"; string pattern = ""; int[] expected = new int[] { 0, 1, 2, 3 }; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(expected, result); }
[Fact] public void TestEmptyContentAndEmptyPattern() { string content = ""; string pattern = ""; int[] expected = new int[] { 0 }; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(expected, result); }
[Fact] public void TestEmptyContentAndNonEmptyPattern() { string content = ""; string pattern = "a"; int[] expected = new int[0]; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(expected, result); }
[Fact] public void TestMatchAtEnd() { string content = "abc"; string pattern = "c"; int[] expected = new int[] { 2 }; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(expected, result); }
[Fact] public void TestMatchAtBeginning() { string content = "abc"; string pattern = "a"; int[] expected = new int[] { 0 }; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(expected, result); }
[Fact] public void TestMatchInMiddle() { string content = "hello world"; string pattern = "o w"; int[] expected = new int[] { 4 }; int[] result = Method_id_359.NaiveSearch(content, pattern); Assert.Equal(expected, result); }

    }
}
