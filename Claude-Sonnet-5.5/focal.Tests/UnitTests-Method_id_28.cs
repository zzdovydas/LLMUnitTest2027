using Xunit;

namespace focal.Tests
{
    public class Method_id_28Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMultipleDistinctElementsPrintsCommaSeparated() { var input = new int[] { 1, 2, 3 }; var originalOut = Console.Out; using (var writer = new System.IO.StringWriter()) { Console.SetOut(writer); try { Method_id_28.PrintArray(input); } finally { Console.SetOut(originalOut); } Assert.Equal("1, 2, 3" + Environment.NewLine, writer.ToString()); } }
[Fact] public void TestSingleElementPrintsWithoutComma() { var input = new int[] { 5 }; var originalOut = Console.Out; using (var writer = new System.IO.StringWriter()) { Console.SetOut(writer); try { Method_id_28.PrintArray(input); } finally { Console.SetOut(originalOut); } Assert.Equal("5" + Environment.NewLine, writer.ToString()); } }
[Fact] public void TestEmptyArrayPrintsOnlyNewLine() { var input = new int[0]; var originalOut = Console.Out; using (var writer = new System.IO.StringWriter()) { Console.SetOut(writer); try { Method_id_28.PrintArray(input); } finally { Console.SetOut(originalOut); } Assert.Equal(Environment.NewLine, writer.ToString()); } }
[Fact] public void TestDuplicateOfLastElementPrintsWithoutCommaForEachMatch() { var input = new int[] { 1, 2, 1 }; var originalOut = Console.Out; using (var writer = new System.IO.StringWriter()) { Console.SetOut(writer); try { Method_id_28.PrintArray(input); } finally { Console.SetOut(originalOut); } Assert.Equal("11, 2, 1".Substring(0, 0) + "1" + "2, " + "1" + Environment.NewLine, writer.ToString()); } }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_28.PrintArray(null)); }

    }
}
