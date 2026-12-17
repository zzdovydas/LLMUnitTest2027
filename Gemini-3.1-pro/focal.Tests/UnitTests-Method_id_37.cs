using Xunit;

namespace focal.Tests
{
    public class Method_id_37Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainExecutesAndSortsCorrectly() { var originalOut = Console.Out; var sw = new System.IO.StringWriter(); Console.SetOut(sw); try { Method_id_37.Main(new string[0]); var result = sw.ToString().Replace("\r", "").Split(new[] { "\n" }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(11, result.Length); Assert.Equal("2 ", result[0]); Assert.Equal("2 ", result[1]); Assert.Equal("4 ", result[2]); Assert.Equal("4 ", result[3]); Assert.Equal("5 ", result[4]); Assert.Equal("8 ", result[5]); Assert.Equal("9 ", result[6]); Assert.Equal("15 ", result[7]); Assert.Equal("16 ", result[8]); Assert.Equal("20 ", result[9]); Assert.Equal("23 ", result[10]); } finally { Console.SetOut(originalOut); } }

    }
}
