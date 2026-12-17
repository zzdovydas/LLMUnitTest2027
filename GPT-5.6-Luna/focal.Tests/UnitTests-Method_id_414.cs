using Xunit;

namespace focal.Tests
{
    public class Method_id_414Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestAllCharactersMatchReturnsOne() { string input = "abc"; char[] symbols = new[] { 'a', 'b', 'c' }; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(1d, result); }
[Fact] void TestNoCharactersMatchReturnsZero() { string input = "abc"; char[] symbols = new[] { 'x' }; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(0d, result); }
[Fact] void TestMixedCharactersCountsOnlySymbols() { string input = "aaba"; char[] symbols = new[] { 'a' }; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(0.75d, result); }
[Fact] void TestEmptyStringReturnsNaN() { string input = ""; char[] symbols = new[] { 'a' }; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.True(double.IsNaN(result)); }
[Fact] void TestEmptySymbolsReturnsZeroForNonEmptyString() { string input = "abc"; char[] symbols = new char[0]; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(0d, result); }
[Fact] void TestNullStringThrowsNullReferenceException() { char[] symbols = new[] { 'a' }; System.Action act = () => Method_id_414.GetSymbolsPercentage(null, symbols); Assert.Throws<System.NullReferenceException>(act); }
[Fact] void TestNullSymbolsThrowsArgumentNullException() { string input = "a"; System.Action act = () => Method_id_414.GetSymbolsPercentage(input, null); Assert.Throws<System.ArgumentNullException>(act); }

    }
}
