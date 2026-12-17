using Xunit;

namespace focal.Tests
{
    public class Method_id_295Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestTypicalSentenceReversesEachWord()
{
    var input = "Hello world";
    var expected = "olleH dlrow";

    var actual = Method_id_295.ReverseStringInSentenceOp(input);

    Xunit.Assert.Equal(expected, actual);
}
[Fact]
void TestSingleWordIsReversed()
{
    var input = "OpenAI";
    var expected = "IAnepO";

    var actual = Method_id_295.ReverseStringInSentenceOp(input);

    Xunit.Assert.Equal(expected, actual);
}
[Fact]
void TestEmptyInputReturnsEmptyString()
{
    var input = string.Empty;
    var expected = string.Empty;

    var actual = Method_id_295.ReverseStringInSentenceOp(input);

    Xunit.Assert.Equal(expected, actual);
}
[Fact]
void TestMultipleConsecutiveSpacesArePreserved()
{
    var input = "one  two   three";
    var expected = "eno  owt   eerht";

    var actual = Method_id_295.ReverseStringInSentenceOp(input);

    Xunit.Assert.Equal(expected, actual);
}
[Fact]
void TestLeadingAndTrailingSpacesArePreserved()
{
    var input = "  hello world  ";
    var expected = "  olleh dlrow  ";

    var actual = Method_id_295.ReverseStringInSentenceOp(input);

    Xunit.Assert.Equal(expected, actual);
}
[Fact]
void TestInputContainingOnlySpacesIsPreserved()
{
    var input = "     ";
    var expected = "     ";

    var actual = Method_id_295.ReverseStringInSentenceOp(input);

    Xunit.Assert.Equal(expected, actual);
}
[Fact]
void TestPunctuationDigitsAndMixedCharactersAreReversed()
{
    var input = "C# 2024!";
    var expected = "#C !4202";

    var actual = Method_id_295.ReverseStringInSentenceOp(input);

    Xunit.Assert.Equal(expected, actual);
}
[Fact]
void TestNullInputThrowsNullReferenceException()
{
    string input = null;

    Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_295.ReverseStringInSentenceOp(input));
}

    }
}
