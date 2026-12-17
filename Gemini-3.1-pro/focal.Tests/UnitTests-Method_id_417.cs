using Xunit;

namespace focal.Tests
{
    public class Method_id_417Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { char[] input = null; Assert.Throws<NullReferenceException>(() => Method_id_417.GetWord(input)); }
[Fact] public void TestEmptyArrayReturnsEmptyString() { char[] input = new char[0]; string result = Method_id_417.GetWord(input); Assert.Equal(string.Empty, result); }
[Fact] public void TestArrayWithoutSpacesReturnsFullString() { char[] input = new char[] { 'H', 'e', 'l', 'l', 'o' }; string result = Method_id_417.GetWord(input); Assert.Equal("Hello", result); }
[Fact] public void TestArrayWithSpaceReturnsSubstringBeforeSpace() { char[] input = new char[] { 'a', 'b', 'c', ' ', 'd', 'e' }; string result = Method_id_417.GetWord(input); Assert.Equal("abc", result); }
[Fact] public void TestArrayStartingWithSpaceReturnsEmptyString() { char[] input = new char[] { ' ', 'a', 'b', 'c' }; string result = Method_id_417.GetWord(input); Assert.Equal(string.Empty, result); }

    }
}
