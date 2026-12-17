using Xunit;

namespace focal.Tests
{
    public class Method_id_417Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsEmptyString() { char[] word = new char[0]; string result = Method_id_417.GetWord(word); Assert.Equal("", result); }
[Fact] internal void TestSingleCharacterWithoutSpace() { char[] word = new char[] { 'a' }; string result = Method_id_417.GetWord(word); Assert.Equal("a", result); }
[Fact] internal void TestMultipleCharactersWithoutSpace() { char[] word = new char[] { 'h', 'e', 'l', 'l', 'o' }; string result = Method_id_417.GetWord(word); Assert.Equal("hello", result); }
[Fact] internal void TestSingleSpaceReturnsEmptyString() { char[] word = new char[] { ' ' }; string result = Method_id_417.GetWord(word); Assert.Equal("", result); }
[Fact] internal void TestWordFollowedBySpace() { char[] word = new char[] { 't', 'e', 's', 't', ' ' }; string result = Method_id_417.GetWord(word); Assert.Equal("test", result); }
[Fact] internal void TestWordFollowedBySpaceAndMoreCharacters() { char[] word = new char[] { 'f', 'i', 'r', 's', 't', ' ', 's', 'e', 'c', 'o', 'n', 'd' }; string result = Method_id_417.GetWord(word); Assert.Equal("first", result); }
[Fact] internal void TestSpaceAtBeginning() { char[] word = new char[] { ' ', 'w', 'o', 'r', 'd' }; string result = Method_id_417.GetWord(word); Assert.Equal("", result); }
[Fact] internal void TestMultipleSpaces() { char[] word = new char[] { ' ', ' ', ' ' }; string result = Method_id_417.GetWord(word); Assert.Equal("", result); }
[Fact] internal void TestSpecialCharacters() { char[] word = new char[] { '@', '#', '$', '%' }; string result = Method_id_417.GetWord(word); Assert.Equal("@#$%", result); }
[Fact] internal void TestNumericCharacters() { char[] word = new char[] { '1', '2', '3', '4', '5' }; string result = Method_id_417.GetWord(word); Assert.Equal("12345", result); }

    }
}
