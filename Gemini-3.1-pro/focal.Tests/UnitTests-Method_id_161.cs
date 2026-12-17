using Xunit;

namespace focal.Tests
{
    public class Method_id_161Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetUserInputWithNullPatternReturnsTrimmedInput() { var originalIn = Console.In; try { using var stringReader = new System.IO.StringReader("  hello  "); Console.SetIn(stringReader); var result = Method_id_161.GetUserInput(); Assert.Equal("hello", result); } finally { Console.SetIn(originalIn); } }
[Fact] public void TestGetUserInputWithValidPatternReturnsInput() { var originalIn = Console.In; try { using var stringReader = new System.IO.StringReader("123"); Console.SetIn(stringReader); var result = Method_id_161.GetUserInput("^\\d+$"); Assert.Equal("123", result); } finally { Console.SetIn(originalIn); } }
[Fact] public void TestGetUserInputWithInvalidPatternReturnsNull() { var originalIn = Console.In; var originalOut = Console.Out; try { using var stringReader = new System.IO.StringReader("abc"); using var stringWriter = new System.IO.StringWriter(); Console.SetIn(stringReader); Console.SetOut(stringWriter); var result = Method_id_161.GetUserInput("^\\d+$"); Assert.Null(result); Assert.Contains("abc is not valid.", stringWriter.ToString()); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }

    }
}
