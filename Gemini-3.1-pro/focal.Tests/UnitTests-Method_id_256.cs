using Xunit;

namespace focal.Tests
{
    public class Method_id_256Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PrintWelcomeWritesExpectedOutputAndRestoresColor() { var originalOut = System.Console.Out; using var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); try { var originalColor = System.Console.ForegroundColor; Method_id_256.PrintWelcome(); Assert.Equal(originalColor, System.Console.ForegroundColor); var expected = "#########################################\n#                    #\n#    Welcome to the SimpleShop    #\n#                    #\n#########################################\n\n"; Assert.Equal(expected, sw.ToString()); } finally { System.Console.SetOut(originalOut); } }

    }
}
