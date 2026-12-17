using Xunit;

namespace focal.Tests
{
    public class Method_id_256Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PrintWelcomeOutputsCorrectMessageWithColorChange() { var originalForeground = Console.ForegroundColor; var output = new StringBuilder(); using (var writer = new StringWriter(output)) { Console.SetOut(writer); Method_id_256.PrintWelcome(); Console.SetOut(Console.Out); } var written = output.ToString(); Assert.Contains("#########################################", written); Assert.Contains("Welcome to the SimpleShop", written); Assert.Contains("########################################", written); Assert.Equal(originalForeground, Console.ForegroundColor); }

    }
}
