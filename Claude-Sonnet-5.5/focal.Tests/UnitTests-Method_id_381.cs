using Xunit;

namespace focal.Tests
{
    public class Method_id_381Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSearchPatternInMiddleReturnsIndex() { var sut = new Method_id_381(); var result = sut.Search("abcabcabd", "abd"); Assert.Equal(6, result); }
[Fact] public void TestSearchNoMatchReturnsMinusOne() { var sut = new Method_id_381(); var result = sut.Search("abc", "xyz"); Assert.Equal(-1, result); }
[Fact] public void TestSearchRepeatedPrefixPatternReturnsIndex() { var sut = new Method_id_381(); var result = sut.Search("ababcabcabababd", "ababd"); Assert.Equal(10, result); }
[Fact] public void TestSearchMatchAtStartReturnsZero() { var sut = new Method_id_381(); var result = sut.Search("hello", "he"); Assert.Equal(0, result); }
[Fact] public void TestSearchInputShorterThanPatternReturnsMinusOne() { var sut = new Method_id_381(); var result = sut.Search("ab", "abc"); Assert.Equal(-1, result); }
[Fact] public void TestSearchSingleCharPatternReturnsIndex() { var sut = new Method_id_381(); var result = sut.Search("abc", "c"); Assert.Equal(2, result); }
[Fact] public void TestSearchEmptyInputReturnsMinusOne() { var sut = new Method_id_381(); var result = sut.Search("", "a"); Assert.Equal(-1, result); }
[Fact] public void TestSearchBothEmptyReturnsMinusOne() { var sut = new Method_id_381(); var result = sut.Search("", ""); Assert.Equal(-1, result); }
[Fact] public void TestSearchEmptyPatternWithNonEmptyInputThrowsIndexOutOfRangeException() { var sut = new Method_id_381(); Assert.Throws<IndexOutOfRangeException>(() => sut.Search("a", "")); }
[Fact] public void TestSearchRepeatedCharsPatternReturnsIndex() { var sut = new Method_id_381(); var result = sut.Search("aaaab", "aaab"); Assert.Equal(1, result); }
[Fact] public void TestSearchNullPatternThrowsNullReferenceException() { var sut = new Method_id_381(); Assert.Throws<NullReferenceException>(() => sut.Search("abc", null)); }
[Fact] public void TestSearchNullInputThrowsNullReferenceException() { var sut = new Method_id_381(); Assert.Throws<NullReferenceException>(() => sut.Search(null, "a")); }

    }
}
