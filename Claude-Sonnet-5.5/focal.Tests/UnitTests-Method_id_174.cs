using Xunit;

namespace focal.Tests
{
    public class Method_id_174Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { string word = ""; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, result); }
[Fact] public void TestNoVowelsReturnsZero() { string word = "bcdfg"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, result); }
[Fact] public void TestAllVowelsLowercaseReturnsFive() { string word = "aeiou"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(5, result); }
[Fact] public void TestAllVowelsUppercaseReturnsFive() { string word = "AEIOU"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(5, result); }
[Fact] public void TestMixedCaseWordCountsVowels() { string word = "Hello World"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(3, result); }
[Fact] public void TestRepeatedVowelsCountsAll() { string word = "aaEEii"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(6, result); }
[Fact] public void TestDigitsAndSymbolsReturnsZero() { string word = "12345!@#$%"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string word = null; Assert.Throws<NullReferenceException>(() => Method_id_174.GetNumberOfVowels(word)); }

    }
}
