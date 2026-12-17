using Xunit;

namespace focal.Tests
{
    public class Method_id_302Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyPatternReturnsZero() { var sut = new Method_id_302(); string text = "abc"; string pattern = ""; var result = sut.BruteSearch(text, pattern); Assert.Equal(0, result); }
[Fact] void TestEmptyTextAndPatternReturnsZero() { var sut = new Method_id_302(); string text = ""; string pattern = ""; var result = sut.BruteSearch(text, pattern); Assert.Equal(0, result); }
[Fact] void TestPatternLongerThanTextReturnsMinusOne() { var sut = new Method_id_302(); string text = "ab"; string pattern = "abc"; var result = sut.BruteSearch(text, pattern); Assert.Equal(-1, result); }
[Fact] void TestEmptyTextWithNonemptyPatternReturnsMinusOne() { var sut = new Method_id_302(); string text = ""; string pattern = "a"; var result = sut.BruteSearch(text, pattern); Assert.Equal(-1, result); }
[Fact] void TestMatchAtBeginningReturnsZero() { var sut = new Method_id_302(); string text = "abcdef"; string pattern = "abc"; var result = sut.BruteSearch(text, pattern); Assert.Equal(0, result); }
[Fact] void TestMatchAfterEarlierMismatchesReturnsFirstMatchIndex() { var sut = new Method_id_302(); string text = "xxabcxx"; string pattern = "abc"; var result = sut.BruteSearch(text, pattern); Assert.Equal(2, result); }
[Fact] void TestPartialMatchThenMismatchReturnsMinusOne() { var sut = new Method_id_302(); string text = "abx"; string pattern = "abc"; var result = sut.BruteSearch(text, pattern); Assert.Equal(-1, result); }
[Fact] void TestNoMatchAcrossAllAlignmentsReturnsMinusOne() { var sut = new Method_id_302(); string text = "aaaa"; string pattern = "b"; var result = sut.BruteSearch(text, pattern); Assert.Equal(-1, result); }
[Fact] void TestOverlappingOccurrencesReturnEarliestIndex() { var sut = new Method_id_302(); string text = "aaaaa"; string pattern = "aaa"; var result = sut.BruteSearch(text, pattern); Assert.Equal(0, result); }
[Fact] void TestNullTextThrowsNullReferenceException() { var sut = new Method_id_302(); string text = null; string pattern = "a"; var exception = Assert.Throws<System.NullReferenceException>(() => sut.BruteSearch(text, pattern)); Assert.NotNull(exception); }
[Fact] void TestNullPatternThrowsNullReferenceException() { var sut = new Method_id_302(); string text = "abc"; string pattern = null; var exception = Assert.Throws<System.NullReferenceException>(() => sut.BruteSearch(text, pattern)); Assert.NotNull(exception); }

    }
}
