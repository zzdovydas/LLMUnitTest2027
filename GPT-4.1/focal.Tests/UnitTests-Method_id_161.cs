using Xunit;

namespace focal.Tests
{
    public class Method_id_161Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetUserInput_ReturnsTrimmedInput_WhenValidPatternIsNull() { var input = "   testinput   "; var stringReader = new System.IO.StringReader(input + "\n"); var originalIn = Console.In; Console.SetIn(stringReader); try { var result = Method_id_161.GetUserInput(null); Assert.Equal("testinput", result); } finally { Console.SetIn(originalIn); } }
[Fact] public void GetUserInput_ReturnsNullAndWritesError_WhenInputDoesNotMatchPattern() { var input = "  invalid  "; var stringReader = new System.IO.StringReader(input + "\n"); var stringWriter = new System.IO.StringWriter(); var originalIn = Console.In; var originalOut = Console.Out; var originalColor = Console.ForegroundColor; Console.SetIn(stringReader); Console.SetOut(stringWriter); try { var result = Method_id_161.GetUserInput("^valid$"); Assert.Null(result); var output = stringWriter.ToString(); Assert.Contains("is not valid", output); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); Console.ForegroundColor = originalColor; } }
[Fact] public void GetUserInput_ReturnsTrimmedInput_WhenInputMatchesPattern() { var input = "    valid   "; var stringReader = new System.IO.StringReader(input + "\n"); var originalIn = Console.In; Console.SetIn(stringReader); try { var result = Method_id_161.GetUserInput("^valid$"); Assert.Equal("valid", result); } finally { Console.SetIn(originalIn); } }

    }
}
