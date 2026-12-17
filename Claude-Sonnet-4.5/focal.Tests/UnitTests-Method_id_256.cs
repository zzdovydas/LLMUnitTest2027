using Xunit;

namespace focal.Tests
{
    public class Method_id_256Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPrintWelcomeChangesConsoleColorAndWritesMessage() { var originalColor = Console.ForegroundColor; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_256.PrintWelcome(); var result = output.ToString(); Assert.Contains("#########################################", result); Assert.Contains("Welcome to the SimpleShop", result); Assert.Equal(originalColor, Console.ForegroundColor); }
[Fact] internal void TestPrintWelcomeRestoresOriginalConsoleColor() { Console.ForegroundColor = ConsoleColor.Green; var originalColor = Console.ForegroundColor; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_256.PrintWelcome(); Assert.Equal(originalColor, Console.ForegroundColor); }
[Fact] internal void TestPrintWelcomeOutputsCorrectNumberOfLines() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_256.PrintWelcome(); var result = output.ToString(); var lines = result.Split('\n'); Assert.True(lines.Length >= 5); }
[Fact] internal void TestPrintWelcomeOutputContainsAllExpectedText() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_256.PrintWelcome(); var result = output.ToString(); Assert.Contains("#########################################", result); Assert.Contains("#                    #", result); Assert.Contains("#    Welcome to the SimpleShop    #", result); Assert.Contains("#########################################", result); }

    }
}
