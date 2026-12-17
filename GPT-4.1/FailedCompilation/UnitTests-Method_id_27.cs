using Xunit;

namespace focal.Tests
{
    public class Method_id_27Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidIntInputsReturnsArray() { var inputValues = new Queue<string>(new[] { "10", "20", "30", "quit" }); var expected = new[] { 10, 20, 30 }; var consoleInput = new System.IO.StringReader(string.Join(System.Environment.NewLine, inputValues)); var consoleOutput = new System.IO.StringWriter(); var originalIn = Console.In; var originalOut = Console.Out; Console.SetIn(consoleInput); Console.SetOut(consoleOutput); try { var result = Method_id_27.GetInputArray(); Assert.Equal(expected, result); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }
[Fact] public void TestNoValidInputReturnsEmptyArray() { var inputValues = new Queue<string>(new[] { "hello" }); var expected = new int[0]; var consoleInput = new System.IO.StringReader(string.Join(System.Environment.NewLine, inputValues)); var consoleOutput = new System.IO.StringWriter(); var originalIn = Console.In; var originalOut = Console.Out; Console.SetIn(consoleInput); Console.SetOut(consoleOutput); try { var result = Method_id_27.GetInputArray(); Assert.Empty(result); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }
[Fact] public void TestFirstInputInvalidStopsImmediately() { var inputValues = new Queue<string>(new[] { "abc" }); var expected = new int[0]; var consoleInput = new System.IO.StringReader(string.Join(System.Environment.NewLine, inputValues)); var consoleOutput = new System.IO.StringWriter(); var originalIn = Console.In; var originalOut = Console.Out; Console.SetIn(consoleInput); Console.SetOut(consoleOutput); try { var result = Method_id_27.GetInputArray(); Assert.Equal(expected, result); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }
[Fact] public void TestValidThenInvalidInputReturnsNumbersBeforeInvalid() { var inputValues = new Queue<string>(new[] { "1", "2", "notanint" }); var expected = new[] { 1, 2 }; var consoleInput = new System.IO.StringReader(string.Join(System.Environment.NewLine, inputValues)); var consoleOutput = new System.IO.StringWriter(); var originalIn = Console.In; var originalOut = Console.Out; Console.SetIn(consoleInput); Console.SetOut(consoleOutput); try { var result = Method_id_27.GetInputArray(); Assert.Equal(expected, result); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }

    }
}
