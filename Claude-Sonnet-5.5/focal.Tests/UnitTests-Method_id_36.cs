using Xunit;

namespace focal.Tests
{
    public class Method_id_36Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MainPrintsTwentyLines() { var original = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { try { Method_id_36.Main(new string[0]); } catch (InvalidOperationException) { } } finally { Console.SetOut(original); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(20, lines.Length); }
[Fact] public void MainPrintsSortedNumbersInSecondHalf() { var original = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { try { Method_id_36.Main(new string[0]); } catch (InvalidOperationException) { } } finally { Console.SetOut(original); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); var sorted = lines.Skip(10).Select(int.Parse).ToArray(); Assert.Equal(10, sorted.Length); for (int k = 0; k < sorted.Length - 1; k++) { Assert.True(sorted[k] <= sorted[k + 1]); } }
[Fact] public void MainSortedOutputIsPermutationOfGeneratedNumbers() { var original = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { try { Method_id_36.Main(new string[0]); } catch (InvalidOperationException) { } } finally { Console.SetOut(original); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); var first = lines.Take(10).Select(int.Parse).OrderBy(x => x).ToArray(); var second = lines.Skip(10).Select(int.Parse).ToArray(); Assert.Equal(first, second); }
[Fact] public void MainGeneratedNumbersAreWithinRange() { var original = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { try { Method_id_36.Main(new string[0]); } catch (InvalidOperationException) { } } finally { Console.SetOut(original); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); foreach (var line in lines) { int value = int.Parse(line); Assert.InRange(value, 1, 99); } }
[Fact] public void MainMultipleRunsAlwaysProduceSortedOutput() { var original = Console.Out; try { for (int run = 0; run < 30; run++) { var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_36.Main(new string[0]); } catch (InvalidOperationException) { } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); var first = lines.Take(10).Select(int.Parse).OrderBy(x => x).ToArray(); var second = lines.Skip(10).Select(int.Parse).ToArray(); Assert.Equal(first, second); } } finally { Console.SetOut(original); } }

    }
}
