using Xunit;

namespace focal.Tests
{
    public class Method_id_417Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMethodId417GetWordNullInputThrowsNullReferenceException() { char[] word = null; Assert.Throws<NullReferenceException>(() => Method_id_417.GetWord(word)); }
[Fact] public void TestMethodId417GetWordEmptyArrayReturnsEmptyString() { char[] word = new char[0]; string result = Method_id_417.GetWord(word); Assert.Equal("", result); }
[Fact] public void TestMethodId417GetWordNoSpaceReturnsFullWord() { char[] word = { 'a', 'b', 'c' }; string result = Method_id_417.GetWord(word); Assert.Equal("abc", result); }
[Fact] public void TestMethodId417GetWordSpaceInMiddleReturnsSubString() { char[] word = { 'h', 'e', 'l', 'l', 'o', ' ', 'w', 'o', 'r', 'l', 'd' }; string result = Method_id_417.GetWord(word); Assert.Equal("hello", result); }
[Fact] public void TestMethodId417GetWordStartsWithSpaceReturnsEmptyString() { char[] word = { ' ', 'h', 'e', 'l', 'l', 'o' }; string result = Method_id_417.GetWord(word); Assert.Equal("", result); }
[Fact] public void TestMethodId417GetWordEndsWithSpaceReturnsWordBeforeSpace() { char[] word = { 'h', 'e', 'l', 'l', 'o', ' ' }; string result = Method_id_417.GetWord(word); Assert.Equal("hello", result); }
[Fact] public void TestMethodId417GetWordOnlySpaceReturnsEmptyString() { char[] word = { ' ' }; string result = Method_id_417.GetWord(word); Assert.Equal("", result); }
[Fact] public void TestMethodId417GetWordSingleCharacterNoSpaceReturnsCharacter() { char[] word = { 'a' }; string result = Method_id_417.GetWord(word); Assert.Equal("a", result); }

    }
}
