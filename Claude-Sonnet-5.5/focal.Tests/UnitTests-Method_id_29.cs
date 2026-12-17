using Xunit;

namespace focal.Tests
{
    public class Method_id_29Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainPrintsOriginalAndSortedArray() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_29.Main(new string[0]); } finally { Console.SetOut(originalOut); } var output = writer.ToString().Replace("\r\n", "\n"); Assert.Equal("Original array :\n98 43 33 67 44 12 \nSorted array :\n12 33 43 44 67 98 \n", output); }
[Fact] public void TestMainDoesNotThrowWithNullArgs() { var originalOut = Console.Out; Console.SetOut(new System.IO.StringWriter()); try { var exception = Record.Exception(() => Method_id_29.Main(null)); Assert.Null(exception); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestMainOutputContainsSortedHeader() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_29.Main(new string[] { "arg" }); } finally { Console.SetOut(originalOut); } var output = writer.ToString(); Assert.Contains("Original array :", output); Assert.Contains("Sorted array :", output); Assert.EndsWith("98 " + Environment.NewLine.Replace("\r\n", "\n").Replace("\n", "\n"), output.Replace("\r\n", "\n")); }

    }
}
