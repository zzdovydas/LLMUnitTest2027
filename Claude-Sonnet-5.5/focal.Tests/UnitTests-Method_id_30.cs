using Xunit;

namespace focal.Tests
{
    public class Method_id_30Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRunAppOutputsSortedStudents() { var original = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_30.runApp(); } finally { Console.SetOut(original); } var expected = string.Join(Environment.NewLine, new[] { "Advaith", "Chandni", "Faisal", "Guru", "Kamleshwar", "Karuna", "Mark", "Nazia", "Sangeeta", "Tania" }) + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestRunAppOutputsTenLines() { var original = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_30.runApp(); } finally { Console.SetOut(original); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(10, lines.Length); }
[Fact] public void TestRunAppFirstAndLastLines() { var original = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_30.runApp(); } finally { Console.SetOut(original); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal("Advaith", lines[0]); Assert.Equal("Tania", lines[9]); }
[Fact] public void TestRunAppOutputIsInAscendingOrder() { var original = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_30.runApp(); } finally { Console.SetOut(original); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); for (int i = 1; i < lines.Length; i++) { Assert.True(lines[i].CompareTo(lines[i - 1]) >= 0); } }
[Fact] public void TestRunAppOutputContainsAllOriginalStudents() { var original = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_30.runApp(); } finally { Console.SetOut(original); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); var names = new[] { "Karuna", "Mark", "Advaith", "Sangeeta", "Nazia", "Faisal", "Tania", "Guru", "Chandni", "Kamleshwar" }; foreach (var name in names) { Assert.Contains(name, lines); } }
[Fact] public void TestRunAppDoesNotThrow() { var original = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { var exception = Record.Exception(() => Method_id_30.runApp()); Assert.Null(exception); } finally { Console.SetOut(original); } }

    }
}
