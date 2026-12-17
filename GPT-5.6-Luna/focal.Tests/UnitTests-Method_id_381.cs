using Xunit;

namespace focal.Tests
{
    public class Method_id_381Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchReturnsZeroWhenPatternMatchesAtStart() { var sut = new Method_id_381(); var result = sut.Search("abcabc", "abc"); Assert.Equal(0, result); }
[Fact] public void SearchReturnsFirstOccurrenceWhenPatternRepeats() { var sut = new Method_id_381(); var result = sut.Search("xxababa", "aba"); Assert.Equal(2, result); }
[Fact] public void SearchReturnsMatchAfterPrefixFallback() { var sut = new Method_id_381(); var result = sut.Search("abababaca", "ababaca"); Assert.Equal(2, result); }
[Fact] public void SearchReturnsMinusOneWhenFallbackIsExhausted() { var sut = new Method_id_381(); var result = sut.Search("abababd", "ababaca"); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsMatchAfterLeadingMismatch() { var sut = new Method_id_381(); var result = sut.Search("xabc", "abc"); Assert.Equal(1, result); }
[Fact] public void SearchReturnsMinusOneWhenPatternIsAbsent() { var sut = new Method_id_381(); var result = sut.Search("xyz", "abc"); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsMinusOneWhenInputIsEmpty() { var sut = new Method_id_381(); var result = sut.Search(string.Empty, "abc"); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsMinusOneWhenPatternIsLongerThanInput() { var sut = new Method_id_381(); var result = sut.Search("ab", "abcd"); Assert.Equal(-1, result); }
[Fact] public void SearchFindsSingleCharacterPattern() { var sut = new Method_id_381(); var result = sut.Search("ba", "a"); Assert.Equal(1, result); }
[Fact] public void SearchReturnsMinusOneWhenSingleCharacterPatternIsAbsent() { var sut = new Method_id_381(); var result = sut.Search("abc", "z"); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsMinusOneForEmptyInputAndEmptyPattern() { var sut = new Method_id_381(); var result = sut.Search(string.Empty, string.Empty); Assert.Equal(-1, result); }
[Fact] public void SearchThrowsIndexOutOfRangeExceptionForEmptyPatternWithNonEmptyInput() { var sut = new Method_id_381(); var exception = Assert.Throws<System.IndexOutOfRangeException>(() => sut.Search("abc", string.Empty)); Assert.NotNull(exception); }
[Fact] public void SearchThrowsNullReferenceExceptionWhenInputIsNull() { var sut = new Method_id_381(); var exception = Assert.Throws<System.NullReferenceException>(() => sut.Search(null, "abc")); Assert.NotNull(exception); }
[Fact] public void SearchThrowsNullReferenceExceptionWhenPatternIsNull() { var sut = new Method_id_381(); var exception = Assert.Throws<System.NullReferenceException>(() => sut.Search("abc", null)); Assert.NotNull(exception); }

    }
}
