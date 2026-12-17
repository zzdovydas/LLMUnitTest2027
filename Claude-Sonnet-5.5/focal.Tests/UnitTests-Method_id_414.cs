using Xunit;

namespace focal.Tests
{
    public class Method_id_414Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAllCharsMatchReturnsOne() { string s = "aaa"; char[] symbols = new char[] { 'a' }; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.Equal(1.0, result); }
[Fact] public void TestNoCharsMatchReturnsZero() { string s = "abc"; char[] symbols = new char[] { 'x', 'y' }; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.Equal(0.0, result); }
[Fact] public void TestSomeCharsMatchReturnsFraction() { string s = "abcd"; char[] symbols = new char[] { 'a', 'b' }; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.Equal(0.5, result); }
[Fact] public void TestEmptyStringReturnsNaN() { string s = ""; char[] symbols = new char[] { 'a' }; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.True(double.IsNaN(result)); }
[Fact] public void TestEmptySymbolsReturnsZero() { string s = "abc"; char[] symbols = new char[0]; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.Equal(0.0, result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { char[] symbols = new char[] { 'a' }; Assert.Throws<NullReferenceException>(() => Method_id_414.GetSymbolsPercentage(null, symbols)); }
[Fact] public void TestNullSymbolsThrowsArgumentNullException() { Assert.Throws<ArgumentNullException>(() => Method_id_414.GetSymbolsPercentage("abc", null)); }
[Fact] public void TestRepeatedCharsCountedEachTime() { string s = "aabb"; char[] symbols = new char[] { 'a' }; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.Equal(0.5, result, 5); }

    }
}
