using Xunit;

namespace focal.Tests
{
    public class Method_id_417Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestNullInputThrowsNullReferenceException()
{
    char[] word = null;
    var exception = Assert.Throws<NullReferenceException>(() => Method_id_417.GetWord(word));
    Assert.IsType<NullReferenceException>(exception);
}
[Fact]
void TestEmptyArrayReturnsEmptyString()
{
    char[] word = new char[0];
    string result = Method_id_417.GetWord(word);
    Assert.Equal(string.Empty, result);
}
[Fact]
void TestLeadingSpaceReturnsEmptyString()
{
    char[] word = new[] { ' ', 'a', 'b' };
    string result = Method_id_417.GetWord(word);
    Assert.Equal(string.Empty, result);
}
[Fact]
void TestStopsAtFirstSpace()
{
    char[] word = new[] { 'h', 'e', 'l', 'l', 'o', ' ', 'w', 'o', 'r', 'l', 'd' };
    string result = Method_id_417.GetWord(word);
    Assert.Equal("hello", result);
}
[Fact]
void TestReturnsAllCharactersWhenThereIsNoSpace()
{
    char[] word = new[] { 'c', 'o', 'd', 'e' };
    string result = Method_id_417.GetWord(word);
    Assert.Equal("code", result);
}
[Fact]
void TestOnlyLiteralSpaceTerminatesWord()
{
    char[] word = new[] { '\t', '\n', '\r', '\0', 'é' };
    string result = Method_id_417.GetWord(word);
    Assert.Equal("\t\n\r\0é", result);
}

    }
}
