using Xunit;

namespace focal.Tests
{
    public class Method_id_10Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainMethodRunsToCompletion() { var args = new string[0]; var originalOut = Console.Out; var originalIn = Console.In; var output = new System.IO.StringWriter(); var input = new System.IO.StringReader("a\n"); Console.SetOut(output); Console.SetIn(input); var originalSetWindowSize = typeof(Console).GetMethod("SetWindowSize"); var originalSetCursorPosition = typeof(Console).GetMethod("SetCursorPosition"); Method_id_10.Main(args); Console.SetOut(originalOut); Console.SetIn(originalIn); Assert.True(output.ToString().Contains("Done!!!!!!!!!")); }

    }
}
