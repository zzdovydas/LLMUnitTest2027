using Xunit;

namespace focal.Tests
{
    public class Method_id_36Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestMainExecutesWithoutException() { var originalOut = Console.Out; var originalIn = Console.In; try { var output = new StringBuilder(); var writer = new System.IO.StringWriter(output); Console.SetOut(writer); var input = new System.IO.StringReader("\n"); Console.SetIn(input); Method_id_36.Main(new string[0]); Assert.True(true); } finally { Console.SetOut(originalOut); Console.SetIn(originalIn); } }

    }
}
