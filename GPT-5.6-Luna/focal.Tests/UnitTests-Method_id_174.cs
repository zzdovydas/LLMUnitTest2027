using Xunit;

namespace focal.Tests
{
    public class Method_id_174Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyInputReturnsZero() { string word = string.Empty; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, actual); }
[Fact] void TestConsonantsAndNonLettersReturnZero() { string word = "rhythms 123!"; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, actual); }
[Fact] void TestLowercaseVowelsReturnsTheirCount() { string word = "aoeiu"; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(5, actual); }
[Fact] void TestUppercaseAndMixedCaseVowelsAreCounted() { string word = "aEioU"; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(5, actual); }
[Fact] void TestRepeatedVowelsAreCountedIndividually() { string word = "Aaaaeeee"; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(8, actual); }
[Fact] void TestMixedTextCountsOnlyVowels() { string word = "Hello, WORLD! 123"; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(3, actual); }
[Fact] void TestNullInputThrowsNullReferenceException() { string word = null; System.Action act = () => Method_id_174.GetNumberOfVowels(word); System.NullReferenceException exception = Assert.Throws<System.NullReferenceException>(act); Assert.NotNull(exception); }

    }
}
