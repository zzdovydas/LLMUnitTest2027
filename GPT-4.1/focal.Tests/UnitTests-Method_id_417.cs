using Xunit;

namespace focal.Tests
{
    public class Method_id_417Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetWordEmptyArrayReturnsEmptyString() { var input = new char[0]; var result = Method_id_417.GetWord(input); Assert.Equal(string.Empty, result); }
[Fact] public void GetWordArrayWithNoSpaceReturnsFullString() { var input = new char[] { 'h', 'e', 'l', 'l', 'o' }; var result = Method_id_417.GetWord(input); Assert.Equal("hello", result); }
[Fact] public void GetWordArrayStartsWithSpaceReturnsEmptyString() { var input = new char[] { ' ', 'h', 'e', 'l', 'l', 'o' }; var result = Method_id_417.GetWord(input); Assert.Equal(string.Empty, result); }
[Fact] public void GetWordArrayWithSpaceInMiddleStopsAtSpace() { var input = new char[] { 't', 'e', 's', 't', ' ', 'c', 'a', 's', 'e' }; var result = Method_id_417.GetWord(input); Assert.Equal("test", result); }
[Fact] public void GetWordArrayWithSpaceAtEndReturnsFullString() { var input = new char[] { 'h', 'i', ' ' }; var result = Method_id_417.GetWord(input); Assert.Equal("hi", result); }

    }
}
