using Xunit;

namespace focal.Tests
{
    public class Method_id_360Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindSingleOccurrence() { string text = "hello world"; string pattern = "world"; var expected = new System.Collections.Generic.List<int> { 6 }; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, result); }
[Fact] public void TestFindMultipleOccurrences() { string text = "abababa"; string pattern = "aba"; var expected = new System.Collections.Generic.List<int> { 0, 2, 4 }; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, result); }
[Fact] public void TestFindNoOccurrences() { string text = "abcdef"; string pattern = "gh"; var expected = new System.Collections.Generic.List<int>(); var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, result); }
[Fact] public void TestPatternLongerThanText() { string text = "abc"; string pattern = "abcd"; var expected = new System.Collections.Generic.List<int>(); var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, result); }
[Fact] public void TestEmptyTextAndPatternThrowsIndexOutOfRangeException() { string text = ""; string pattern = ""; Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_360.FindAllOccurrences(text, pattern)); }
[Fact] public void TestPatternEqualsText() { string text = "exactmatch"; string pattern = "exactmatch"; var expected = new System.Collections.Generic.List<int> { 0 }; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, result); }
[Fact] public void TestMatchAtEnd() { string text = "prefixmatch"; string pattern = "match"; var expected = new System.Collections.Generic.List<int> { 6 }; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, result); }

    }
}
