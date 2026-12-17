using Xunit;

namespace focal.Tests
{
    public class Method_id_174Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { var result = Method_id_174.GetNumberOfVowels(""); Assert.Equal(0, result); }
[Fact] public void TestStringWithNoVowelsReturnsZero() { var result = Method_id_174.GetNumberOfVowels("bcdfg"); Assert.Equal(0, result); }
[Fact] public void TestStringWithAllLowercaseVowelsReturnsCorrectCount() { var result = Method_id_174.GetNumberOfVowels("aeiou"); Assert.Equal(5, result); }
[Fact] public void TestStringWithAllUppercaseVowelsReturnsCorrectCount() { var result = Method_id_174.GetNumberOfVowels("AEIOU"); Assert.Equal(5, result); }
[Fact] public void TestStringWithMixedVowelsAndConsonantsReturnsCorrectCount() { var result = Method_id_174.GetNumberOfVowels("AbEcIdOfU"); Assert.Equal(5, result); }
[Fact] public void TestStringWithDuplicateVowelsReturnsCorrectCount() { var result = Method_id_174.GetNumberOfVowels("aaooeeiiuu"); Assert.Equal(10, result); }
[Fact] public void TestStringWithNonLetterCharactersReturnsCorrectVowelCount() { var result = Method_id_174.GetNumberOfVowels("a1e-o.u!?"); Assert.Equal(5, result); }

    }
}
