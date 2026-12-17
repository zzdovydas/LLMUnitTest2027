using Xunit;

namespace focal.Tests
{
    public class Method_id_37Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainSortsArrayCorrectly() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_37.Main(new string[0]); var result = output.ToString(); var lines = result.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(11, lines.Length); Assert.Contains("2 ", lines[0]); Assert.Contains("2 ", lines[1]); Assert.Contains("4 ", lines[2]); Assert.Contains("4 ", lines[3]); Assert.Contains("5 ", lines[4]); Assert.Contains("8 ", lines[5]); Assert.Contains("9 ", lines[6]); Assert.Contains("15 ", lines[7]); Assert.Contains("16 ", lines[8]); Assert.Contains("20 ", lines[9]); Assert.Contains("23 ", lines[10]); }
[Fact] public void TestMainExecutesWithoutException() { var output = new System.IO.StringWriter(); Console.SetOut(output); var exception = Record.Exception(() => Method_id_37.Main(new string[0])); Assert.Null(exception); }
[Fact] public void TestMainProducesOutput() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_37.Main(new string[0]); var result = output.ToString(); Assert.NotEmpty(result); }
[Fact] public void TestMainSortsInAscendingOrder() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_37.Main(new string[0]); var result = output.ToString(); var lines = result.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); var numbers = lines.Select(l => int.Parse(l.Trim())).ToArray(); for (int i = 0; i < numbers.Length - 1; i++) { Assert.True(numbers[i] <= numbers[i + 1]); } }

    }
}
