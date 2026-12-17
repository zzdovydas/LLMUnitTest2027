using Xunit;

namespace focal.Tests
{
    public class Method_id_302Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBruteSearchPatternFoundAtBeginningReturnsZero() { var instance = new Method_id_302(); var result = instance.BruteSearch("hello", "he"); Assert.Equal(0, result); }
[Fact] public void TestBruteSearchPatternFoundInMiddleReturnsIndex() { var instance = new Method_id_302(); var result = instance.BruteSearch("hello", "ll"); Assert.Equal(2, result); }
[Fact] public void TestBruteSearchPatternFoundAtEndReturnsIndex() { var instance = new Method_id_302(); var result = instance.BruteSearch("hello", "lo"); Assert.Equal(3, result); }
[Fact] public void TestBruteSearchPatternNotFoundReturnsMinusOne() { var instance = new Method_id_302(); var result = instance.BruteSearch("hello", "world"); Assert.Equal(-1, result); }
[Fact] public void TestBruteSearchPatternLongerThanTextReturnsMinusOne() { var instance = new Method_id_302(); var result = instance.BruteSearch("hi", "hello"); Assert.Equal(-1, result); }
[Fact] public void TestBruteSearchEmptyPatternReturnsZero() { var instance = new Method_id_302(); var result = instance.BruteSearch("hello", ""); Assert.Equal(0, result); }
[Fact] public void TestBruteSearchEmptyTextAndEmptyPatternReturnsZero() { var instance = new Method_id_302(); var result = instance.BruteSearch("", ""); Assert.Equal(0, result); }
[Fact] public void TestBruteSearchPartialMatchContinuesCorrectly() { var instance = new Method_id_302(); var result = instance.BruteSearch("abacadabra", "cad"); Assert.Equal(3, result); }
[Fact] public void TestBruteSearchNullTextThrowsNullReferenceException() { var instance = new Method_id_302(); Assert.Throws<NullReferenceException>(() => instance.BruteSearch(null, "pattern")); }
[Fact] public void TestBruteSearchNullPatternThrowsNullReferenceException() { var instance = new Method_id_302(); Assert.Throws<NullReferenceException>(() => instance.BruteSearch("text", null)); }

    }
}
