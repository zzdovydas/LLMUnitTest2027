using Xunit;

namespace focal.Tests
{
    public class Method_id_36Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainWithEmptyArgumentsWritesAndSortsValues() { var originalOutput = System.Console.Out; var writer = new System.IO.StringWriter(System.Globalization.CultureInfo.InvariantCulture); try { System.Console.SetOut(writer); try { Method_id_36.Main(System.Array.Empty<string>()); } catch (System.InvalidOperationException) { } var lines = writer.ToString().Split(new[] { System.Environment.NewLine }, System.StringSplitOptions.RemoveEmptyEntries); Assert.Equal(20, lines.Length); var generated = new int[10]; var sorted = new int[10]; for (var i = 0; i < 10; i++) { generated[i] = System.Int32.Parse(lines[i], System.Globalization.CultureInfo.InvariantCulture); sorted[i] = System.Int32.Parse(lines[i + 10], System.Globalization.CultureInfo.InvariantCulture); Assert.InRange(generated[i], 1, 99); Assert.InRange(sorted[i], 1, 99); } for (var i = 1; i < 10; i++) { Assert.True(sorted[i - 1] <= sorted[i]); } var expected = (int[])generated.Clone(); System.Array.Sort(expected); Assert.Equal(expected, sorted); } finally { System.Console.SetOut(originalOutput); writer.Dispose(); } }
[Fact] public void TestMainWithNullArgumentsExecutesSortingBranch() { var originalOutput = System.Console.Out; var writer = new System.IO.StringWriter(System.Globalization.CultureInfo.InvariantCulture); var observedUnsortedInput = false; try { System.Console.SetOut(writer); for (var attempt = 0; attempt < 10 && !observedUnsortedInput; attempt++) { writer.GetStringBuilder().Clear(); try { Method_id_36.Main(null); } catch (System.InvalidOperationException) { } var lines = writer.ToString().Split(new[] { System.Environment.NewLine }, System.StringSplitOptions.RemoveEmptyEntries); Assert.Equal(20, lines.Length); for (var i = 0; i < 9; i++) { var current = System.Int32.Parse(lines[i], System.Globalization.CultureInfo.InvariantCulture); var next = System.Int32.Parse(lines[i + 1], System.Globalization.CultureInfo.InvariantCulture); if (current > next) { observedUnsortedInput = true; break; } } } Assert.True(observedUnsortedInput); } finally { System.Console.SetOut(originalOutput); writer.Dispose(); } }

    }
}
