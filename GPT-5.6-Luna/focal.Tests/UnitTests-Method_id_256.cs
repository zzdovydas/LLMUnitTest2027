using Xunit;

namespace focal.Tests
{
    public class Method_id_256Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PrintWelcomeWritesExpectedBannerAndRestoresForegroundColor() { var originalOutput = System.Console.Out; var originalColor = System.Console.ForegroundColor; var testColor = System.ConsoleColor.Green; var writer = new System.IO.StringWriter(); var expected = "#########################################\n" + "#                    #\n" + "#    Welcome to the SimpleShop    #\n" + "#                    #\n#" + "########################################\n\n"; System.Console.SetOut(writer); System.Console.ForegroundColor = testColor; try { Method_id_256.PrintWelcome(); var actual = writer.ToString(); Xunit.Assert.Equal(expected, actual); Xunit.Assert.Equal(testColor, System.Console.ForegroundColor); } finally { System.Console.SetOut(originalOutput); System.Console.ForegroundColor = originalColor; } }

    }
}
