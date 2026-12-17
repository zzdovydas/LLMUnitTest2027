using Xunit;

namespace focal.Tests
{
    public class Method_id_59Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPalindromeInputWritesExpectedOutput()
{
    var originalInput = System.Console.In;
    var originalOutput = System.Console.Out;
    var input = new System.IO.StringReader("level" + System.Environment.NewLine);
    var output = new System.IO.StringWriter();
    try
    {
        System.Console.SetIn(input);
        System.Console.SetOut(output);
        Method_id_59.Main();
        var expected = System.String.Join(System.Environment.NewLine, new[]
        {
            "Enter a word:",
            "l",
            "e",
            "v",
            "e",
            "l",
            "l",
            "e",
            "v",
            "e",
            "l",
            "That is a Palindrome."
        }) + System.Environment.NewLine;
        Xunit.Assert.Equal(expected, output.ToString());
    }
    finally
    {
        System.Console.SetIn(originalInput);
        System.Console.SetOut(originalOutput);
        input.Dispose();
        output.Dispose();
    }
}
[Fact] public void TestNonPalindromeInputWritesExpectedOutput()
{
    var originalInput = System.Console.In;
    var originalOutput = System.Console.Out;
    var input = new System.IO.StringReader("abc" + System.Environment.NewLine);
    var output = new System.IO.StringWriter();
    try
    {
        System.Console.SetIn(input);
        System.Console.SetOut(output);
        Method_id_59.Main();
        var expected = System.String.Join(System.Environment.NewLine, new[]
        {
            "Enter a word:",
            "c",
            "b",
            "a",
            "a",
            "b",
            "c",
            "That is not a Palindrome."
        }) + System.Environment.NewLine;
        Xunit.Assert.Equal(expected, output.ToString());
    }
    finally
    {
        System.Console.SetIn(originalInput);
        System.Console.SetOut(originalOutput);
        input.Dispose();
        output.Dispose();
    }
}
[Fact] public void TestEmptyInputWritesPromptAndPalindromeMessage()
{
    var originalInput = System.Console.In;
    var originalOutput = System.Console.Out;
    var input = new System.IO.StringReader(System.Environment.NewLine);
    var output = new System.IO.StringWriter();
    try
    {
        System.Console.SetIn(input);
        System.Console.SetOut(output);
        Method_id_59.Main();
        var expected = System.String.Join(System.Environment.NewLine, new[]
        {
            "Enter a word:",
            "That is a Palindrome."
        }) + System.Environment.NewLine;
        Xunit.Assert.Equal(expected, output.ToString());
    }
    finally
    {
        System.Console.SetIn(originalInput);
        System.Console.SetOut(originalOutput);
        input.Dispose();
        output.Dispose();
    }
}
[Fact] public void TestMissingInputThrowsNullReferenceException()
{
    var originalInput = System.Console.In;
    var originalOutput = System.Console.Out;
    var input = new System.IO.StringReader(System.String.Empty);
    var output = new System.IO.StringWriter();
    try
    {
        System.Console.SetIn(input);
        System.Console.SetOut(output);
        Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_59.Main());
        Xunit.Assert.Equal("Enter a word:" + System.Environment.NewLine, output.ToString());
    }
    finally
    {
        System.Console.SetIn(originalInput);
        System.Console.SetOut(originalOutput);
        input.Dispose();
        output.Dispose();
    }
}

    }
}
