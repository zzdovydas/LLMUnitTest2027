using Xunit;

namespace focal.Tests
{
    public class Method_id_457Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleWordReturnsWordWithTrailingSpace() { var obj = new Method_id_457(); var result = obj.ReverseWords("hello"); Assert.Equal("hello ", result); }
[Fact] public void TestMultipleWordsReturnsReversedWithTrailingSpace() { var obj = new Method_id_457(); var result = obj.ReverseWords("the sky is blue"); Assert.Equal("blue is sky the ", result); }
[Fact] public void TestEmptyStringReturnsSingleSpace() { var obj = new Method_id_457(); var result = obj.ReverseWords(""); Assert.Equal(" ", result); }
[Fact] public void TestMultipleSpacesBetweenWordsPreservesEmptyEntries() { var obj = new Method_id_457(); var result = obj.ReverseWords("a  b"); Assert.Equal(" b a ", result); }
[Fact] public void TestLeadingAndTrailingSpaces() { var obj = new Method_id_457(); var result = obj.ReverseWords(" a b "); Assert.Equal("  b a  ", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { var obj = new Method_id_457(); Assert.Throws<NullReferenceException>(() => obj.ReverseWords(null)); }

    }
}
