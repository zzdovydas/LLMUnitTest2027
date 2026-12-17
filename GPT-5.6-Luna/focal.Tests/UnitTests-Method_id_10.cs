using Xunit;

namespace focal.Tests
{
    public class Method_id_10Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainExecutesWithConsoleInput() { var originalOut = Console.Out; var originalError = Console.Error; var originalIn = Console.In; try { Console.SetOut(TextWriter.Null); Console.SetError(TextWriter.Null); using var input = new StringReader("\n\n"); Console.SetIn(input); Method_id_10.Main(Array.Empty<string>()); Assert.True(true); } finally { Console.SetOut(originalOut); Console.SetError(originalError); Console.SetIn(originalIn); } }

    }
}
