using Xunit;

namespace focal.Tests
{
    public class Method_id_389Tests
    {
        // Generated tests will be inserted below.
        class MethodId389Tests
{
    [Fact]
    void TestEmptyStringReturnsEmptyString()
    {
        string input = string.Empty;
        string result = Method_id_389.reverseStringRecursively(input);
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    void TestSingleCharacterReturnsSameCharacter()
    {
        string input = "A";
        string result = Method_id_389.reverseStringRecursively(input);
        Assert.Equal("A", result);
    }

    [Fact]
    void TestMultipleCharactersReturnsReversedString()
    {
        string input = "hello";
        string result = Method_id_389.reverseStringRecursively(input);
        Assert.Equal("olleh", result);
    }

    [Fact]
    void TestRepeatedCharactersReturnsReversedString()
    {
        string input = "aaabbb";
        string result = Method_id_389.reverseStringRecursively(input);
        Assert.Equal("bbbaaa", result);
    }

    [Fact]
    void TestWhitespaceAndPunctuationAreReversed()
    {
        string input = "a b!?";
        string result = Method_id_389.reverseStringRecursively(input);
        Assert.Equal("?!b a", result);
    }

    [Fact]
    void TestUnicodeCharactersAreReversed()
    {
        string input = "café漢";
        string result = Method_id_389.reverseStringRecursively(input);
        Assert.Equal("漢éfac", result);
    }

    [Fact]
    void TestNullInputThrowsNullReferenceException()
    {
        string input = null;
        Assert.Throws<System.NullReferenceException>(() => Method_id_389.reverseStringRecursively(input));
    }
}

    }
}
