using Xunit;

namespace focal.Tests
{
    public class Method_id_414Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetSymbolsPercentageThrowsNullReferenceExceptionForNullString() { Assert.Throws<NullReferenceException>(() => Method_id_414.GetSymbolsPercentage(null, new char[] { 'a' })); }
[Fact] public void GetSymbolsPercentageReturnsNaNForEmptyString() { Assert.True(double.IsNaN(Method_id_414.GetSymbolsPercentage("", new char[] { 'a', 'b' }))); }
[Fact] public void GetSymbolsPercentageReturnsZeroForEmptySymbolsArray() { Assert.Equal(0.0, Method_id_414.GetSymbolsPercentage("hello", new char[] { })); }
[Fact] public void GetSymbolsPercentageReturnsZeroWhenNoSymbolsMatch() { Assert.Equal(0.0, Method_id_414.GetSymbolsPercentage("abcde", new char[] { 'x', 'y', 'z' })); }
[Fact] public void GetSymbolsPercentageReturnsOneWhenAllSymbolsMatch() { Assert.Equal(1.0, Method_id_414.GetSymbolsPercentage("banana", new char[] { 'b', 'a', 'n' })); }
[Fact] public void GetSymbolsPercentageReturnsCorrectPercentageForSomeMatches() { Assert.Equal(6.0 / 11.0, Method_id_414.GetSymbolsPercentage("programming", new char[] { 'g', 'r', 'm' })); }
[Fact] public void GetSymbolsPercentageHandlesCaseSensitivityNoMatch() { Assert.Equal(0.0, Method_id_414.GetSymbolsPercentage("HelloWorld", new char[] { 'h', 'w' })); }
[Fact] public void GetSymbolsPercentageHandlesCaseSensitivityWithMatches() { Assert.Equal(4.0 / 10.0, Method_id_414.GetSymbolsPercentage("HelloWorld", new char[] { 'H', 'W', 'o' })); }
[Fact] public void GetSymbolsPercentageWithSingleCharacterStringMatch() { Assert.Equal(1.0, Method_id_414.GetSymbolsPercentage("a", new char[] { 'a' })); }
[Fact] public void GetSymbolsPercentageWithSingleCharacterStringNoMatch() { Assert.Equal(0.0, Method_id_414.GetSymbolsPercentage("a", new char[] { 'b' })); }
[Fact] public void GetSymbolsPercentageSymbolsArrayContainsDuplicates() { Assert.Equal(0.8, Method_id_414.GetSymbolsPercentage("apple", new char[] { 'p', 'p', 'l', 'e' })); }

    }
}
