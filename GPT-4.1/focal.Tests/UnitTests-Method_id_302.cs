using Xunit;

namespace focal.Tests
{
    public class Method_id_302Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BruteSearchPatternFoundAtStartReturnsZero() { var instance = new Method_id_302(); string T = "abcde"; string P = "ab"; int result = instance.BruteSearch(T, P); Assert.Equal(0, result); }
[Fact] public void BruteSearchPatternFoundAtEndReturnsCorrectIndex() { var instance = new Method_id_302(); string T = "abcde"; string P = "de"; int result = instance.BruteSearch(T, P); Assert.Equal(3, result); }
[Fact] public void BruteSearchPatternNotFoundReturnsMinusOne() { var instance = new Method_id_302(); string T = "abcde"; string P = "fg"; int result = instance.BruteSearch(T, P); Assert.Equal(-1, result); }
[Fact] public void BruteSearchPatternIsLongerThanTextReturnsMinusOne() { var instance = new Method_id_302(); string T = "abc"; string P = "abcd"; int result = instance.BruteSearch(T, P); Assert.Equal(-1, result); }
[Fact] public void BruteSearchPatternIsEmptyReturnsZero() { var instance = new Method_id_302(); string T = "abc"; string P = ""; int result = instance.BruteSearch(T, P); Assert.Equal(0, result); }
[Fact] public void BruteSearchTextAndPatternBothEmptyReturnsZero() { var instance = new Method_id_302(); string T = ""; string P = ""; int result = instance.BruteSearch(T, P); Assert.Equal(0, result); }
[Fact] public void BruteSearchPatternEqualToTextReturnsZero() { var instance = new Method_id_302(); string T = "abc"; string P = "abc"; int result = instance.BruteSearch(T, P); Assert.Equal(0, result); }
[Fact] public void BruteSearchTextEmptyPatternNonEmptyReturnsMinusOne() { var instance = new Method_id_302(); string T = ""; string P = "abc"; int result = instance.BruteSearch(T, P); Assert.Equal(-1, result); }

    }
}
