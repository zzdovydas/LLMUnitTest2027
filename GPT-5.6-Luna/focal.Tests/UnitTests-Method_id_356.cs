using Xunit;

namespace focal.Tests
{
    public class Method_id_356Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyPatternReturnsZero() { var text = "any text"; var pattern = string.Empty; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestNullPatternThrowsNullReferenceException() { var text = "text"; string pattern = null; var exception = Assert.Throws<NullReferenceException>(() => Method_id_356.FindExactPattern(text, pattern)); Assert.NotNull(exception); }
[Fact] public void TestPatternLongerThan31CharactersThrowsArgumentException() { var text = "text"; var pattern = new string('a', 32); var exception = Assert.Throws<ArgumentException>(() => Method_id_356.FindExactPattern(text, pattern)); Assert.Equal("The pattern is longer than 31 characters.", exception.Message); }
[Fact] public void TestEmptyTextReturnsMinusOne() { var text = string.Empty; var pattern = "a"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] public void TestPatternNotFoundReturnsMinusOne() { var text = "abx"; var pattern = "abc"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] public void TestPatternFoundAtBeginningReturnsZero() { var text = "abcxyz"; var pattern = "abc"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestPatternFoundAfterUnmatchedCharactersReturnsFirstIndex() { var text = "xxabcabc"; var pattern = "abc"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(2, result); }
[Fact] public void TestMaximumAllowedPatternLengthReturnsZero() { var text = new string('a', 31); var pattern = new string('a', 31); var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestNullTextThrowsNullReferenceExceptionForNonEmptyPattern() { string text = null; var pattern = "a"; var exception = Assert.Throws<NullReferenceException>(() => Method_id_356.FindExactPattern(text, pattern)); Assert.NotNull(exception); }
[Fact] public void TestNonAsciiPatternCharacterThrowsIndexOutOfRangeException() { var text = "é"; var pattern = "é"; var exception = Assert.Throws<IndexOutOfRangeException>(() => Method_id_356.FindExactPattern(text, pattern)); Assert.NotNull(exception); }
[Fact] public void TestNonAsciiTextCharacterThrowsIndexOutOfRangeException() { var text = "é"; var pattern = "a"; var exception = Assert.Throws<IndexOutOfRangeException>(() => Method_id_356.FindExactPattern(text, pattern)); Assert.NotNull(exception); }

    }
}
