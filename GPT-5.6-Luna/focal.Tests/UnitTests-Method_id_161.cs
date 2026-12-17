using Xunit;

namespace focal.Tests
{
    public class Method_id_161Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNullPatternReturnsTrimmedInput() { lock (typeof(Method_id_161)) { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("  hello world  \n")); var result = Method_id_161.GetUserInput(); Xunit.Assert.Equal("hello world", result); } finally { System.Console.SetIn(originalInput); } } }
[Fact] internal void TestMatchingPatternReturnsTrimmedInput() { lock (typeof(Method_id_161)) { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("  12345  \n")); var result = Method_id_161.GetUserInput("^\\d+$"); Xunit.Assert.Equal("12345", result); } finally { System.Console.SetIn(originalInput); } } }
[Fact] internal void TestNonmatchingPatternReturnsNullAndWritesMessage() { lock (typeof(Method_id_161)) { var originalInput = System.Console.In; var originalOutput = System.Console.Out; var output = new System.IO.StringWriter(); try { System.Console.SetIn(new System.IO.StringReader("abc  \n")); System.Console.SetOut(output); var result = Method_id_161.GetUserInput("^\\d+$"); Xunit.Assert.Null(result); Xunit.Assert.Equal("abc is not valid." + System.Environment.NewLine, output.ToString()); } finally { System.Console.SetIn(originalInput); System.Console.SetOut(originalOutput); } } }
[Fact] internal void TestWhitespaceOnlyInputWithEmptyPatternReturnsEmptyString() { lock (typeof(Method_id_161)) { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("   \n")); var result = Method_id_161.GetUserInput("^$"); Xunit.Assert.Equal(string.Empty, result); } finally { System.Console.SetIn(originalInput); } } }
[Fact] internal void TestEndOfInputThrowsNullReferenceException() { lock (typeof(Method_id_161)) { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader(string.Empty)); Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_161.GetUserInput()); } finally { System.Console.SetIn(originalInput); } } }
[Fact] internal void TestMalformedPatternThrowsArgumentException() { lock (typeof(Method_id_161)) { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("abc\n")); Xunit.Assert.Throws<System.ArgumentException>(() => Method_id_161.GetUserInput("[")); } finally { System.Console.SetIn(originalInput); } } }

    }
}
