using Xunit;

namespace focal.Tests
{
    public class Method_id_174Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { string word = ""; int expected = 0; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(expected, actual); }
[Fact] public void TestNoVowelsReturnsZero() { string word = "rhythm"; int expected = 0; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(expected, actual); }
[Fact] public void TestAllLowercaseVowelsReturnsCount() { string word = "aeiou"; int expected = 5; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(expected, actual); }
[Fact] public void TestMixedCaseVowelsReturnsCorrectCount() { string word = "AEIOUaeiou"; int expected = 10; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(expected, actual); }
[Fact] public void TestMixedCaseAndConsonantsReturnsCorrectCount() { string word = "Hello World"; int expected = 3; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithDuplicateVowelsReturnsCorrectCount() { string word = "banana"; int expected = 3; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(expected, actual); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string word = null; Assert.Throws<System.NullReferenceException>(() => Method_id_174.GetNumberOfVowels(word)); }
[Fact] public void TestOnlyConsonantsReturnsZero() { string word = "bcdfg"; int expected = 0; int actual = Method_id_174.GetNumberOfVowels(word); Assert.Equal(expected, actual); }

    }
}
