using Xunit;

namespace focal.Tests
{
    public class Method_id_161Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetUserInputReturnsTrimmedInputWhenNoPattern() { var originalIn = Console.In; try { var stringReader = new StringReader("  hello world  "); Console.SetIn(stringReader); var result = Method_id_161.GetUserInput(null); Assert.Equal("hello world", result); } finally { Console.SetIn(originalIn); } }
[Fact] public void GetUserInputReturnsMatchingInputWithPattern() { var originalIn = Console.In; try { var stringReader = new StringReader("validinput"); Console.SetIn(stringReader); var pattern = "^[a-zA-Z]+$"; var result = Method_id_161.GetUserInput(pattern); Assert.Equal("validinput", result); } finally { Console.SetIn(originalIn); } }
[Fact] public void GetUserInputReturnsNullAndWritesErrorMessageWhenInputDoesNotMatchPattern() { var originalIn = Console.In; var originalOut = Console.Out; try { var stringReader = new StringReader("invalid123"); Console.SetIn(stringReader); var stringWriter = new StringWriter(); Console.SetOut(stringWriter); var pattern = "^[a-zA-Z]+$"; var result = Method_id_161.GetUserInput(pattern); Assert.Null(result); var consoleOutput = stringWriter.ToString(); Assert.Contains("invalid123 is not valid.", consoleOutput); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }
[Fact] public void GetUserInputHandlesWhitespaceInputWhenNoPattern() { var originalIn = Console.In; try { var stringReader = new StringReader("   "); Console.SetIn(stringReader); var result = Method_id_161.GetUserInput(null); Assert.Equal("", result); } finally { Console.SetIn(originalIn); } }

    }
}
