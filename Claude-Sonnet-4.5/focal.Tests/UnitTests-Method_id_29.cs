using Xunit;

namespace focal.Tests
{
    public class Method_id_29Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestMainSortsArrayCorrectly() { var output = new StringBuilder(); var originalOut = Console.Out; try { using (var writer = new System.IO.StringWriter(output)) { Console.SetOut(writer); Method_id_29.Main(new string[0]); } } finally { Console.SetOut(originalOut); } string result = output.ToString(); Assert.Contains("Original array :", result); Assert.Contains("Sorted array :", result); Assert.Contains("12 33 43 44 67 98", result); }
[Fact] internal void TestMainOutputContainsOriginalArray() { var output = new StringBuilder(); var originalOut = Console.Out; try { using (var writer = new System.IO.StringWriter(output)) { Console.SetOut(writer); Method_id_29.Main(new string[0]); } } finally { Console.SetOut(originalOut); } string result = output.ToString(); Assert.Contains("98", result); Assert.Contains("43", result); Assert.Contains("33", result); Assert.Contains("67", result); Assert.Contains("44", result); Assert.Contains("12", result); }
[Fact] internal void TestMainExecutesWithoutException() { var output = new StringBuilder(); var originalOut = Console.Out; try { using (var writer = new System.IO.StringWriter(output)) { Console.SetOut(writer); var exception = Record.Exception(() => Method_id_29.Main(new string[0])); Assert.Null(exception); } } finally { Console.SetOut(originalOut); } }
[Fact] internal void TestMainBubbleSortInnerLoopExecuted() { var output = new StringBuilder(); var originalOut = Console.Out; try { using (var writer = new System.IO.StringWriter(output)) { Console.SetOut(writer); Method_id_29.Main(new string[0]); } } finally { Console.SetOut(originalOut); } string result = output.ToString(); string[] lines = result.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries); Assert.True(lines.Length >= 2); Assert.Contains("Sorted array :", lines[1]); }
[Fact] internal void TestMainSwapOperationOccurs() { var output = new StringBuilder(); var originalOut = Console.Out; try { using (var writer = new System.IO.StringWriter(output)) { Console.SetOut(writer); Method_id_29.Main(new string[0]); } } finally { Console.SetOut(originalOut); } string result = output.ToString(); int sortedStart = result.IndexOf("Sorted array :"); string sortedPortion = result.Substring(sortedStart); Assert.Contains("12", sortedPortion); Assert.DoesNotContain("98 43 33 67 44 12", sortedPortion); }

    }
}
