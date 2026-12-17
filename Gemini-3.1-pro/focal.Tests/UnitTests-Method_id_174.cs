using Xunit;

namespace focal.Tests
{
    public class Method_id_174Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNormalWordReturnsVowelCount() { string word = "hello"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(2, result); }
[Fact] public void TestNoVowelsReturnsZero() { string word = "rhythm"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, result); }
[Fact] public void TestUppercaseVowelsReturnsVowelCount() { string word = "AEIOU"; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(5, result); }
[Fact] public void TestEmptyStringReturnsZero() { string word = ""; int result = Method_id_174.GetNumberOfVowels(word); Assert.Equal(0, result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string word = null; Assert.Throws<NullReferenceException>(() => Method_id_174.GetNumberOfVowels(word)); }

    }
}
