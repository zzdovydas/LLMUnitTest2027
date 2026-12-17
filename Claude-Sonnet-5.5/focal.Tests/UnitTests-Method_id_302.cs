using Xunit;

namespace focal.Tests
{
    public class Method_id_302Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchAtStartReturnsZero() { var obj = new Method_id_302(); int result = obj.BruteSearch("abcdef", "abc"); Assert.Equal(0, result); }
[Fact] public void TestMatchInMiddleReturnsIndex() { var obj = new Method_id_302(); int result = obj.BruteSearch("abcdef", "cd"); Assert.Equal(2, result); }
[Fact] public void TestMatchAtEndReturnsIndex() { var obj = new Method_id_302(); int result = obj.BruteSearch("abcdef", "ef"); Assert.Equal(4, result); }
[Fact] public void TestNoMatchReturnsMinusOne() { var obj = new Method_id_302(); int result = obj.BruteSearch("abcdef", "xyz"); Assert.Equal(-1, result); }
[Fact] public void TestPartialMatchThenMismatchReturnsMinusOne() { var obj = new Method_id_302(); int result = obj.BruteSearch("abcabd", "abe"); Assert.Equal(-1, result); }
[Fact] public void TestPatternLongerThanTextReturnsMinusOne() { var obj = new Method_id_302(); int result = obj.BruteSearch("ab", "abc"); Assert.Equal(-1, result); }
[Fact] public void TestEmptyPatternReturnsZero() { var obj = new Method_id_302(); int result = obj.BruteSearch("abc", ""); Assert.Equal(0, result); }
[Fact] public void TestEmptyTextNonEmptyPatternReturnsMinusOne() { var obj = new Method_id_302(); int result = obj.BruteSearch("", "a"); Assert.Equal(-1, result); }
[Fact] public void TestBothEmptyReturnsZero() { var obj = new Method_id_302(); int result = obj.BruteSearch("", ""); Assert.Equal(0, result); }
[Fact] public void TestRepeatedPatternReturnsFirstOccurrence() { var obj = new Method_id_302(); int result = obj.BruteSearch("abababab", "bab"); Assert.Equal(1, result); }
[Fact] public void TestNullTextThrowsNullReferenceException() { var obj = new Method_id_302(); Assert.Throws<NullReferenceException>(() => obj.BruteSearch(null, "a")); }
[Fact] public void TestNullPatternThrowsNullReferenceException() { var obj = new Method_id_302(); Assert.Throws<NullReferenceException>(() => obj.BruteSearch("abc", null)); }

    }
}
