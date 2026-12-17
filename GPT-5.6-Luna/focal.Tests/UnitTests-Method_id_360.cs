using Xunit;

namespace focal.Tests
{
    public class Method_id_360Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindsSingleOccurrence() { var text = "abc"; var pattern = "b"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(new[] { 1 }, result); }
[Fact] public void TestFindsOverlappingOccurrences() { var text = "aaaa"; var pattern = "aa"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(new[] { 0, 1, 2 }, result); }
[Fact] public void TestReturnsEmptyWhenPatternDoesNotOccur() { var text = "abcdef"; var pattern = "xyz"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Empty(result); }
[Fact] public void TestReturnsEmptyWhenPatternIsLongerThanText() { var text = "ab"; var pattern = "abcd"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Empty(result); }
[Fact] public void TestReturnsEmptyForEmptyTextAndNonEmptyPattern() { var text = ""; var pattern = "a"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Empty(result); }
[Fact] public void TestFindsPatternThatMatchesEntireText() { var text = "pattern"; var pattern = "pattern"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(new[] { 0 }, result); }
[Fact] public void TestThrowsForEmptyPatternWithNonEmptyText() { Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_360.FindAllOccurrences("abc", "")); }
[Fact] public void TestThrowsForBothInputsEmpty() { Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_360.FindAllOccurrences("", "")); }
[Fact] public void TestThrowsForNullText() { Assert.Throws<System.NullReferenceException>(() => Method_id_360.FindAllOccurrences(null, "a")); }
[Fact] public void TestThrowsForNullPattern() { Assert.Throws<System.NullReferenceException>(() => Method_id_360.FindAllOccurrences("a", null)); }
[Fact] public void TestRejectsHashCollisionAtFirstCharacter() { var text = new string(new[] { (char)36461, (char)15258 }); var pattern = new string(new[] { (char)0, (char)0 }); var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Empty(result); }
[Fact] public void TestRejectsHashCollisionAfterMatchingPrefix() { var text = new string(new[] { (char)0, (char)36461, (char)15258 }); var pattern = new string(new[] { (char)0, (char)0, (char)0 }); var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Empty(result); }
[Fact] public void TestFindsOccurrencesAtBeginningAndEnd() { var text = "ababa"; var pattern = "aba"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(new[] { 0, 2 }, result); }
[Fact] public void TestHandlesUnicodeCharacters() { var text = "αβγαβ"; var pattern = "αβ"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(new[] { 0, 3 }, result); }

    }
}
