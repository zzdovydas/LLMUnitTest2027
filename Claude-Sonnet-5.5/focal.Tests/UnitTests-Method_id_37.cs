using Xunit;

namespace focal.Tests
{
    public class Method_id_37Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainPrintsSortedArrayInAscendingOrder() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_37.Main(new string[0]); } finally { Console.SetOut(originalOut); } var lines = writer.ToString().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).ToArray(); var expected = new[] { "2", "2", "4", "4", "5", "8", "9", "15", "16", "20", "23" }; Assert.Equal(expected, lines); }
[Fact] public void TestMainPrintsElevenLines() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_37.Main(null); } finally { Console.SetOut(originalOut); } var lines = writer.ToString().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(11, lines.Length); }
[Fact] public void TestMainOutputFirstAndLastValues() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_37.Main(new string[] { "arg" }); } finally { Console.SetOut(originalOut); } var lines = writer.ToString().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).ToArray(); Assert.Equal("2", lines.First()); Assert.Equal("23", lines.Last()); }

    }
}
