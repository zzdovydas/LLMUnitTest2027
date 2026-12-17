using Xunit;

namespace focal.Tests
{
    public class Method_id_161Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullPatternReturnsTrimmedInput() { var originalIn = Console.In; try { Console.SetIn(new System.IO.StringReader("  hello  \n")); var result = Method_id_161.GetUserInput(); Assert.Equal("hello", result); } finally { Console.SetIn(originalIn); } }
[Fact] public void TestValidPatternMatchReturnsInput() { var originalIn = Console.In; try { Console.SetIn(new System.IO.StringReader(" 12345 \n")); var result = Method_id_161.GetUserInput("^\\d+$"); Assert.Equal("12345", result); } finally { Console.SetIn(originalIn); } }
[Fact] public void TestInvalidPatternReturnsNullAndWritesMessage() { var originalIn = Console.In; var originalOut = Console.Out; try { var writer = new System.IO.StringWriter(); Console.SetIn(new System.IO.StringReader(" abc \n")); Console.SetOut(writer); var result = Method_id_161.GetUserInput("^\\d+$"); Assert.Null(result); Assert.Contains("abc is not valid.", writer.ToString()); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }
[Fact] public void TestEmptyInputWithNullPatternReturnsEmptyString() { var originalIn = Console.In; try { Console.SetIn(new System.IO.StringReader("   \n")); var result = Method_id_161.GetUserInput(null); Assert.Equal(string.Empty, result); } finally { Console.SetIn(originalIn); } }
[Fact] public void TestNullConsoleInputThrowsNullReferenceException() { var originalIn = Console.In; try { Console.SetIn(new System.IO.StringReader(string.Empty)); Assert.Throws<NullReferenceException>(() => Method_id_161.GetUserInput()); } finally { Console.SetIn(originalIn); } }

    }
}
