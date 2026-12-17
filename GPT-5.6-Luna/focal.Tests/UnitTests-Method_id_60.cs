using Xunit;

namespace focal.Tests
{
    public class Method_id_60Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyWordWritesEmptySubstringsAndPalindromeMessage()
{
    var word = string.Empty;
    var expected = "This is the forwards substring, " + System.Environment.NewLine + "This is the backwards substring, " + System.Environment.NewLine + "This is a palindrome" + System.Environment.NewLine;
    var originalOutput = System.Console.Out;
    using var output = new System.IO.StringWriter();
    System.Console.SetOut(output);
    try
    {
        Method_id_60.Palindrome(word);
        var actual = output.ToString();
        Assert.Equal(expected, actual);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestSingleCharacterWordIsPalindrome()
{
    var word = "a";
    var expected = "This is the forwards substring, " + System.Environment.NewLine + "This is the backwards substring, " + System.Environment.NewLine + "This is a palindrome" + System.Environment.NewLine;
    var originalOutput = System.Console.Out;
    using var output = new System.IO.StringWriter();
    System.Console.SetOut(output);
    try
    {
        Method_id_60.Palindrome(word);
        var actual = output.ToString();
        Assert.Equal(expected, actual);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestEvenLengthPalindromeWritesPalindromeMessage()
{
    var word = "abba";
    var expected = "This is the forwards substring, ab" + System.Environment.NewLine + "This is the backwards substring, ab" + System.Environment.NewLine + "This is a palindrome" + System.Environment.NewLine;
    var originalOutput = System.Console.Out;
    using var output = new System.IO.StringWriter();
    System.Console.SetOut(output);
    try
    {
        Method_id_60.Palindrome(word);
        var actual = output.ToString();
        Assert.Equal(expected, actual);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestOddLengthPalindromeWritesPalindromeMessage()
{
    var word = "abcba";
    var expected = "This is the forwards substring, ab" + System.Environment.NewLine + "This is the backwards substring, ab" + System.Environment.NewLine + "This is a palindrome" + System.Environment.NewLine;
    var originalOutput = System.Console.Out;
    using var output = new System.IO.StringWriter();
    System.Console.SetOut(output);
    try
    {
        Method_id_60.Palindrome(word);
        var actual = output.ToString();
        Assert.Equal(expected, actual);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestEvenLengthNonPalindromeOmitsPalindromeMessage()
{
    var word = "abcd";
    var expected = "This is the forwards substring, ab" + System.Environment.NewLine + "This is the backwards substring, dc" + System.Environment.NewLine;
    var originalOutput = System.Console.Out;
    using var output = new System.IO.StringWriter();
    System.Console.SetOut(output);
    try
    {
        Method_id_60.Palindrome(word);
        var actual = output.ToString();
        Assert.Equal(expected, actual);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestOddLengthNonPalindromeOmitsPalindromeMessage()
{
    var word = "abc";
    var expected = "This is the forwards substring, a" + System.Environment.NewLine + "This is the backwards substring, c" + System.Environment.NewLine;
    var originalOutput = System.Console.Out;
    using var output = new System.IO.StringWriter();
    System.Console.SetOut(output);
    try
    {
        Method_id_60.Palindrome(word);
        var actual = output.ToString();
        Assert.Equal(expected, actual);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestNullWordThrowsNullReferenceException()
{
    string word = null;
    System.Action action = () => Method_id_60.Palindrome(word);
    var exception = Assert.Throws<System.NullReferenceException>(action);
    Assert.NotNull(exception);
}

    }
}
