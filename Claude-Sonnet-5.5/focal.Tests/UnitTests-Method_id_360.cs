using Xunit;

namespace focal.Tests
{
    public class Method_id_360Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleOccurrenceReturnsIndex() { var text = "hello world"; var pattern = "world"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(new List<int> { 6 }, result); }
[Fact] public void TestMultipleOccurrencesReturnsAllIndices() { var text = "abracadabra"; var pattern = "abra"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(new List<int> { 0, 7 }, result); }
[Fact] public void TestOverlappingOccurrencesReturnsAllIndices() { var text = "aaaa"; var pattern = "aa"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(new List<int> { 0, 1, 2 }, result); }
[Fact] public void TestNoOccurrenceReturnsEmptyList() { var text = "abcdef"; var pattern = "xyz"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Empty(result); }
[Fact] public void TestPatternLongerThanTextReturnsEmptyList() { var text = "ab"; var pattern = "abc"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Empty(result); }
[Fact] public void TestEmptyTextWithNonEmptyPatternReturnsEmptyList() { var text = ""; var pattern = "abc"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Empty(result); }
[Fact] public void TestPatternEqualsTextReturnsZeroIndex() { var text = "pattern"; var pattern = "pattern"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(new List<int> { 0 }, result); }
[Fact] public void TestSingleCharacterPatternReturnsAllPositions() { var text = "banana"; var pattern = "a"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(new List<int> { 1, 3, 5 }, result); }
[Fact] public void TestSameLengthDifferentStringsReturnsEmptyList() { var text = "abcd"; var pattern = "abce"; var result = Method_id_360.FindAllOccurrences(text, pattern); Assert.Empty(result); }
[Fact] public void TestBothEmptyThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_360.FindAllOccurrences("", "")); }
[Fact] public void TestEmptyPatternWithNonEmptyTextThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_360.FindAllOccurrences("abc", "")); }

    }
}
