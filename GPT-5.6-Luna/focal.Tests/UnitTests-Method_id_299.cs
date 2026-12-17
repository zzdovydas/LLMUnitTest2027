using Xunit;

namespace focal.Tests
{
    public class Method_id_299Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestNullInputReturnsEmptyString()
{
    string input = null;
    string expected = string.Empty;

    string actual = Method_id_299.GetFirstLetterCapitalOp(input);

    Assert.Equal(expected, actual);
}
[Fact]
public void TestEmptyInputReturnsEmptyString()
{
    string input = string.Empty;
    string expected = string.Empty;

    string actual = Method_id_299.GetFirstLetterCapitalOp(input);

    Assert.Equal(expected, actual);
}
[Fact]
public void TestSingleWordReturnsCapitalizedFirstLetter()
{
    string input = "alpha";
    string expected = "A";

    string actual = Method_id_299.GetFirstLetterCapitalOp(input);

    Assert.Equal(expected, actual);
}
[Fact]
public void TestMultipleWordsReturnsCapitalizedFirstLetters()
{
    string input = "alpha beta gamma";
    string expected = "A B G";

    string actual = Method_id_299.GetFirstLetterCapitalOp(input);

    Assert.Equal(expected, actual);
}
[Fact]
public void TestNonSpaceWhitespaceRemainsWithinWord()
{
    string input = "alpha\tbeta";
    string expected = "A";

    string actual = Method_id_299.GetFirstLetterCapitalOp(input);

    Assert.Equal(expected, actual);
}
[Fact]
public void TestLeadingSpaceThrowsArgumentOutOfRangeException()
{
    string input = " alpha";
    System.Action act = () => Method_id_299.GetFirstLetterCapitalOp(input);

    Assert.Throws<System.ArgumentOutOfRangeException>(act);
}
[Fact]
public void TestTrailingSpaceThrowsArgumentOutOfRangeException()
{
    string input = "alpha ";
    System.Action act = () => Method_id_299.GetFirstLetterCapitalOp(input);

    Assert.Throws<System.ArgumentOutOfRangeException>(act);
}
[Fact]
public void TestConsecutiveSpacesThrowArgumentOutOfRangeException()
{
    string input = "alpha  beta";
    System.Action act = () => Method_id_299.GetFirstLetterCapitalOp(input);

    Assert.Throws<System.ArgumentOutOfRangeException>(act);
}
[Fact]
public void TestWhitespaceOnlyInputThrowsArgumentOutOfRangeException()
{
    string input = " ";
    System.Action act = () => Method_id_299.GetFirstLetterCapitalOp(input);

    Assert.Throws<System.ArgumentOutOfRangeException>(act);
}

    }
}
