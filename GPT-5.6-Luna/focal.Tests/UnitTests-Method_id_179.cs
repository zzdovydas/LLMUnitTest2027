using Xunit;

namespace focal.Tests
{
    public class Method_id_179Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestOddLengthReturnsMiddleCharacter() { string input = "abcde"; string result = Method_id_179.GetMiddleChar(input); Assert.Equal("c", result); }
[Fact] void TestEvenLengthReturnsTwoMiddleCharacters() { string input = "abcd"; string result = Method_id_179.GetMiddleChar(input); Assert.Equal("bc", result); }
[Fact] void TestEmptyStringReturnsEmptyString() { string input = string.Empty; string result = Method_id_179.GetMiddleChar(input); Assert.Equal(string.Empty, result); }
[Fact] void TestSingleCharacterReturnsThatCharacter() { string input = "x"; string result = Method_id_179.GetMiddleChar(input); Assert.Equal("x", result); }
[Fact] void TestTwoCharacterStringReturnsSecondCharacter() { string input = "ab"; string result = Method_id_179.GetMiddleChar(input); Assert.Equal("b", result); }
[Fact] void TestNullStringThrowsNullReferenceException() { string input = null; System.NullReferenceException exception = Assert.Throws<System.NullReferenceException>(() => Method_id_179.GetMiddleChar(input)); Assert.NotNull(exception); }

    }
}
