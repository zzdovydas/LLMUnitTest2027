using Xunit;

namespace focal.Tests
{
    public class Method_id_256Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrintWelcomeWritesWelcomeMessage() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_256.PrintWelcome(); var output = writer.ToString(); Assert.Contains("Welcome to the SimpleShop", output); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestPrintWelcomeOutputExactText() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_256.PrintWelcome(); var expected = "#########################################\n" + "#                    #\n" + "#    Welcome to the SimpleShop    #\n" + "#                    #\n#" + "########################################\n\n"; Assert.Equal(expected, writer.ToString()); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestPrintWelcomeRestoresForegroundColor() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { var before = Console.ForegroundColor; Method_id_256.PrintWelcome(); var after = Console.ForegroundColor; Assert.Equal(before, after); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestPrintWelcomeDoesNotThrow() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { var exception = Record.Exception(() => Method_id_256.PrintWelcome()); Assert.Null(exception); } finally { Console.SetOut(originalOut); } }

    }
}
