using Xunit;

namespace focal.Tests
{
    public class Method_id_414Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSomeSymbolsReturnsCorrectPercentage() { string s = "hello"; char[] symbols = new char[] { 'h', 'o' }; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.Equal(0.4, result); }
[Fact] public void TestNoSymbolsReturnsZero() { string s = "hello"; char[] symbols = new char[] { 'x', 'y' }; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.Equal(0.0, result); }
[Fact] public void TestAllSymbolsReturnsOne() { string s = "hello"; char[] symbols = new char[] { 'h', 'e', 'l', 'o' }; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.Equal(1.0, result); }
[Fact] public void TestEmptyStringReturnsNaN() { string s = ""; char[] symbols = new char[] { 'h' }; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.True(double.IsNaN(result)); }
[Fact] public void TestEmptySymbolsReturnsZero() { string s = "hello"; char[] symbols = new char[0]; double result = Method_id_414.GetSymbolsPercentage(s, symbols); Assert.Equal(0.0, result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string s = null; char[] symbols = new char[] { 'a' }; Assert.Throws<NullReferenceException>(() => Method_id_414.GetSymbolsPercentage(s, symbols)); }
[Fact] public void TestNullSymbolsThrowsArgumentNullException() { string s = "hello"; char[] symbols = null; Assert.Throws<ArgumentNullException>(() => Method_id_414.GetSymbolsPercentage(s, symbols)); }

    }
}
