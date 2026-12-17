using Xunit;

namespace focal.Tests
{
    public class Method_id_381Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchSimpleMatchReturnsCorrectIndex() { var obj = new Method_id_381(); var result = obj.Search("hello world", "world"); Assert.Equal(6, result); }
[Fact] public void SearchNoMatchReturnsMinusOne() { var obj = new Method_id_381(); var result = obj.Search("hello world", "test"); Assert.Equal(-1, result); }
[Fact] public void SearchComplexOverlappingPatternReturnsCorrectIndex() { var obj = new Method_id_381(); var result = obj.Search("ABABDABACDABABCABAB", "ABABCABAB"); Assert.Equal(10, result); }
[Fact] public void SearchRepeatedCharactersReturnsCorrectIndex() { var obj = new Method_id_381(); var result = obj.Search("BAAAAA", "AAAA"); Assert.Equal(1, result); }
[Fact] public void SearchPatternLongerThanInputReturnsMinusOne() { var obj = new Method_id_381(); var result = obj.Search("short", "longerpattern"); Assert.Equal(-1, result); }
[Fact] public void SearchMatchAtBeginningReturnsZero() { var obj = new Method_id_381(); var result = obj.Search("hello world", "hello"); Assert.Equal(0, result); }
[Fact] public void SearchMatchAtEndReturnsCorrectIndex() { var obj = new Method_id_381(); var result = obj.Search("testing string", "string"); Assert.Equal(8, result); }
[Fact] public void SearchPartialMatchAtEndReturnsMinusOne() { var obj = new Method_id_381(); var result = obj.Search("abcabcab", "abcabd"); Assert.Equal(-1, result); }
[Fact] public void SearchSingleCharPatternMatchReturnsCorrectIndex() { var obj = new Method_id_381(); var result = obj.Search("ABCDE", "C"); Assert.Equal(2, result); }
[Fact] public void SearchSingleCharPatternNoMatchReturnsMinusOne() { var obj = new Method_id_381(); var result = obj.Search("ABCD", "E"); Assert.Equal(-1, result); }
[Fact] public void SearchEmptyInputReturnsMinusOne() { var obj = new Method_id_381(); var result = obj.Search("", "a"); Assert.Equal(-1, result); }
[Fact] public void SearchEmptyPatternThrowsIndexOutOfRangeException() { var obj = new Method_id_381(); Assert.Throws<IndexOutOfRangeException>(() => obj.Search("a", "")); }

    }
}
