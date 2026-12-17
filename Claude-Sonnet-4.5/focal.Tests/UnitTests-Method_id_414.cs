using Xunit;

namespace focal.Tests
{
    public class Method_id_414Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsZero() { char[] symbols = new char[] { 'a', 'b', 'c' }; double result = Method_id_414.GetSymbolsPercentage("", symbols); Assert.Equal(0.0, result); }
[Fact] internal void TestStringWithNoMatchingSymbolsReturnsZero() { char[] symbols = new char[] { 'x', 'y', 'z' }; string input = "abcdef"; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(0.0, result); }
[Fact] internal void TestStringWithAllMatchingSymbolsReturnsOne() { char[] symbols = new char[] { 'a', 'b', 'c' }; string input = "abc"; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(1.0, result); }
[Fact] internal void TestStringWithSomeMatchingSymbolsReturnsCorrectPercentage() { char[] symbols = new char[] { 'a', 'b' }; string input = "abcd"; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(0.5, result); }
[Fact] internal void TestStringWithPartialMatchReturnsCorrectPercentage() { char[] symbols = new char[] { '1', '2', '3' }; string input = "12345"; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(0.6, result); }
[Fact] internal void TestSingleCharacterStringWithMatch() { char[] symbols = new char[] { 'x' }; string input = "x"; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(1.0, result); }
[Fact] internal void TestSingleCharacterStringWithoutMatch() { char[] symbols = new char[] { 'y' }; string input = "x"; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(0.0, result); }
[Fact] internal void TestEmptySymbolsArrayReturnsZero() { char[] symbols = new char[0]; string input = "abcdef"; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(0.0, result); }
[Fact] internal void TestStringWithDuplicateMatchingSymbols() { char[] symbols = new char[] { 'a' }; string input = "aaabbb"; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(0.5, result); }
[Fact] internal void TestStringWithSpecialCharacters() { char[] symbols = new char[] { '!', '@', '#' }; string input = "hello!@#world"; double result = Method_id_414.GetSymbolsPercentage(input, symbols); Assert.Equal(0.25, result); }

    }
}
