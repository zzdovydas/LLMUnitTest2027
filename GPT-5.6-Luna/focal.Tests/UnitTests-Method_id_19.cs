using Xunit;

namespace focal.Tests
{
    public class Method_id_19Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyStringReturnsEmptyString()
{
    var method = new Method_id_19();
    var input = string.Empty;

    var result = method.Sort(input);

    Assert.Equal(string.Empty, result);
}
[Fact]
void TestSingleCharacterReturnsSameCharacter()
{
    var method = new Method_id_19();
    var input = "m";

    var result = method.Sort(input);

    Assert.Equal("m", result);
}
[Fact]
void TestAlreadySortedStringRemainsUnchanged()
{
    var method = new Method_id_19();
    var input = "abcd";

    var result = method.Sort(input);

    Assert.Equal("abcd", result);
}
[Fact]
void TestReverseSortedStringIsSorted()
{
    var method = new Method_id_19();
    var input = "dcba";

    var result = method.Sort(input);

    Assert.Equal("abcd", result);
}
[Fact]
void TestStringWithDuplicateAndMixedCharactersIsSorted()
{
    var method = new Method_id_19();
    var input = "bBaA112";

    var result = method.Sort(input);

    Assert.Equal("112ABab", result);
}
[Fact]
void TestWhitespaceAndPunctuationAreSortedByCharacterValue()
{
    var method = new Method_id_19();
    var input = "z A!";

    var result = method.Sort(input);

    Assert.Equal(" !Az", result);
}
[Fact]
void TestNullInputThrowsNullReferenceException()
{
    var method = new Method_id_19();

    Assert.Throws<NullReferenceException>(() => method.Sort(null));
}

    }
}
