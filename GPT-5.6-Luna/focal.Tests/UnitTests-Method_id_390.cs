using Xunit;

namespace focal.Tests
{
    public class Method_id_390Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestEmptyStringReturnsEmptyString()
{
    string input = string.Empty;
    string result = Method_id_390.reverseStringIteratively(input);
    Assert.Equal(string.Empty, result);
}
[Fact]
public void TestSingleCharacterReturnsSameCharacter()
{
    string input = "A";
    string result = Method_id_390.reverseStringIteratively(input);
    Assert.Equal("A", result);
}
[Fact]
public void TestMultipleCharactersReturnsReversedString()
{
    string input = "hello";
    string result = Method_id_390.reverseStringIteratively(input);
    Assert.Equal("olleh", result);
}
[Fact]
public void TestStringWithRepeatedCharactersReturnsCorrectReversal()
{
    string input = "aabbcc";
    string result = Method_id_390.reverseStringIteratively(input);
    Assert.Equal("ccbbaa", result);
}
[Fact]
public void TestPalindromeReturnsSameString()
{
    string input = "racecar";
    string result = Method_id_390.reverseStringIteratively(input);
    Assert.Equal("racecar", result);
}
[Fact]
public void TestStringWithWhitespaceAndSymbolsReturnsReversedString()
{
    string input = " A! b? ";
    string result = Method_id_390.reverseStringIteratively(input);
    Assert.Equal(" ?b !A ", result);
}
[Fact]
public void TestUnicodeStringReturnsReversedString()
{
    string input = "こんにちは";
    string result = Method_id_390.reverseStringIteratively(input);
    Assert.Equal("はちにんこ", result);
}
[Fact]
public void TestNullStringThrowsNullReferenceException()
{
    string input = null;
    Assert.Throws<NullReferenceException>(() => Method_id_390.reverseStringIteratively(input));
}

    }
}
