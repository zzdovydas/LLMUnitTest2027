using Xunit;

namespace focal.Tests
{
    public class Method_id_174Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsZero() { string word = ""; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, result); }
[Fact] internal void TestStringWithNoVowelsReturnsZero() { string word = "bcdfg"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, result); }
[Fact] internal void TestStringWithOnlyVowelsReturnsCorrectCount() { string word = "aeiou"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(5, result); }
[Fact] internal void TestStringWithMixedCaseVowelsReturnsCorrectCount() { string word = "AEIOUaeiou"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(10, result); }
[Fact] internal void TestStringWithConsonantsAndVowelsReturnsCorrectCount() { string word = "hello"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(2, result); }
[Fact] internal void TestStringWithUpperCaseVowelsReturnsCorrectCount() { string word = "HELLO"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(2, result); }
[Fact] internal void TestStringWithSingleVowelReturnsOne() { string word = "a"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(1, result); }
[Fact] internal void TestStringWithSingleConsonantReturnsZero() { string word = "b"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, result); }
[Fact] internal void TestStringWithSpecialCharactersReturnsCorrectCount() { string word = "h@ll0 w0rld!"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, result); }
[Fact] internal void TestStringWithNumbersAndVowelsReturnsCorrectCount() { string word = "a1e2i3o4u5"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(5, result); }
[Fact] internal void TestStringWithRepeatedVowelsReturnsCorrectCount() { string word = "aaaaaeeeeeiiiiiooooouuuuu"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(25, result); }
[Fact] internal void TestStringWithSpacesAndVowelsReturnsCorrectCount() { string word = "a e i o u"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(5, result); }

    }
}
