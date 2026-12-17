using Xunit;

namespace focal.Tests
{
    public class Method_id_30Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestRunAppExecutesWithoutException() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_30.runApp(); var result = output.ToString(); Assert.NotEmpty(result); }
[Fact] internal void TestRunAppSortsStudentsAlphabetically() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_30.runApp(); var result = output.ToString(); var lines = result.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(10, lines.Length); Assert.Equal("Advaith", lines[0]); Assert.Equal("Chandni", lines[1]); Assert.Equal("Faisal", lines[2]); Assert.Equal("Guru", lines[3]); Assert.Equal("Kamleshwar", lines[4]); Assert.Equal("Karuna", lines[5]); Assert.Equal("Mark", lines[6]); Assert.Equal("Nazia", lines[7]); Assert.Equal("Sangeeta", lines[8]); Assert.Equal("Tania", lines[9]); }
[Fact] internal void TestRunAppBubbleSortLogicWithFlagOptimization() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_30.runApp(); var result = output.ToString(); var lines = result.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); for (int i = 0; i < lines.Length - 1; i++) { Assert.True(string.Compare(lines[i], lines[i + 1], StringComparison.Ordinal) <= 0); } }
[Fact] internal void TestRunAppOutputContainsAllStudents() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_30.runApp(); var result = output.ToString(); Assert.Contains("Karuna", result); Assert.Contains("Mark", result); Assert.Contains("Advaith", result); Assert.Contains("Sangeeta", result); Assert.Contains("Nazia", result); Assert.Contains("Faisal", result); Assert.Contains("Tania", result); Assert.Contains("Guru", result); Assert.Contains("Chandni", result); Assert.Contains("Kamleshwar", result); }

    }
}
