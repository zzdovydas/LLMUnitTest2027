using Xunit;

namespace focal.Tests
{
    public class Method_id_417Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestWordWithoutSpaceReturnsWholeWord() { char[] input = new char[] { 'h', 'e', 'l', 'l', 'o' }; string result = Method_id_417.GetWord(input); Assert.Equal("hello", result); }
[Fact] public void TestWordWithSpaceReturnsUpToSpace() { char[] input = new char[] { 'h', 'i', ' ', 't', 'h', 'e', 'r', 'e' }; string result = Method_id_417.GetWord(input); Assert.Equal("hi", result); }
[Fact] public void TestEmptyArrayReturnsEmptyString() { char[] input = new char[0]; string result = Method_id_417.GetWord(input); Assert.Equal("", result); }
[Fact] public void TestLeadingSpaceReturnsEmptyString() { char[] input = new char[] { ' ', 'a', 'b' }; string result = Method_id_417.GetWord(input); Assert.Equal("", result); }
[Fact] public void TestOnlySpacesReturnsEmptyString() { char[] input = new char[] { ' ', ' ', ' ' }; string result = Method_id_417.GetWord(input); Assert.Equal("", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_417.GetWord(null)); }
[Fact] public void TestTrailingSpaceReturnsWordWithoutSpace() { char[] input = new char[] { 'a', 'b', 'c', ' ' }; string result = Method_id_417.GetWord(input); Assert.Equal("abc", result); }

    }
}
