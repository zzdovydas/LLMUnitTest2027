using Xunit;

namespace focal.Tests
{
    public class Method_id_414Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsNaN() { var result = Method_id_414.GetSymbolsPercentage("", new char[] { 'a', 'b' }); Assert.True(double.IsNaN(result)); }
[Fact] public void TestStringWithNoSymbolsReturnsZero() { var result = Method_id_414.GetSymbolsPercentage("abcdef", new char[] { 'x', 'y', 'z' }); Assert.Equal(0.0, result); }
[Fact] public void TestStringWithAllMatchingSymbolsReturnsOne() { var result = Method_id_414.GetSymbolsPercentage("aaa", new char[] { 'a' }); Assert.Equal(1.0, result); }
[Fact] public void TestStringWithSomeMatchingSymbolsReturnsProperPercentage() { var result = Method_id_414.GetSymbolsPercentage("abcabc", new char[] { 'a', 'b' }); Assert.Equal(4.0/6.0, result); }
[Fact] public void TestSymbolsArrayEmptyAlwaysReturnsZero() { var result = Method_id_414.GetSymbolsPercentage("anything", new char[0]); Assert.Equal(0.0, result); }
[Fact] public void TestStringWithSameCharacterDifferentCase() { var result = Method_id_414.GetSymbolsPercentage("AaAa", new char[] { 'A' }); Assert.Equal(2.0/4.0, result); }

    }
}
