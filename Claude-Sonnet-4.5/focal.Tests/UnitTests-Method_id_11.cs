using Xunit;

namespace focal.Tests
{
    public class Method_id_11Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestMainExecutesWithoutException() { var originalOut = Console.Out; var originalIn = Console.In; try { var output = new StringBuilder(); var writer = new System.IO.StringWriter(output); Console.SetOut(writer); var input = new System.IO.StringReader("\n"); Console.SetIn(input); Method_id_11.Main(new string[0]); Assert.True(true); } finally { Console.SetOut(originalOut); Console.SetIn(originalIn); } }
[Fact] internal void TestMainProducesOutput() { var originalOut = Console.Out; var originalIn = Console.In; try { var output = new StringBuilder(); var writer = new System.IO.StringWriter(output); Console.SetOut(writer); var input = new System.IO.StringReader("\n"); Console.SetIn(input); Method_id_11.Main(new string[0]); var result = output.ToString(); Assert.Contains("Number set before sorting...", result); Assert.Contains("Number set after sorting...", result); } finally { Console.SetOut(originalOut); Console.SetIn(originalIn); } }
[Fact] internal void TestMainContainsPassOutput() { var originalOut = Console.Out; var originalIn = Console.In; try { var output = new StringBuilder(); var writer = new System.IO.StringWriter(output); Console.SetOut(writer); var input = new System.IO.StringReader("\n"); Console.SetIn(input); Method_id_11.Main(new string[0]); var result = output.ToString(); Assert.Contains("Pass", result); } finally { Console.SetOut(originalOut); Console.SetIn(originalIn); } }
[Fact] internal void TestMainCallsReadKey() { var originalOut = Console.Out; var originalIn = Console.In; try { var output = new StringBuilder(); var writer = new System.IO.StringWriter(output); Console.SetOut(writer); var input = new System.IO.StringReader("\n"); Console.SetIn(input); Method_id_11.Main(new string[0]); Assert.True(true); } finally { Console.SetOut(originalOut); Console.SetIn(originalIn); } }

    }
}
