using Xunit;

namespace focal.Tests
{
    public class Method_id_28Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrintArrayWithMultipleElementsPrintsCorrectly() { var originalOut = Console.Out; try { using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_28.PrintArray(new int[] { 1, 2, 4 }); Assert.Equal("1, 2, 4" + Environment.NewLine, sw.ToString()); } } finally { Console.SetOut(originalOut); } }
[Fact] public void TestPrintArrayWithDuplicateLastElementPrintsWithoutComma() { var originalOut = Console.Out; try { using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_28.PrintArray(new int[] { 3, 2, 3 }); Assert.Equal("32, 3" + Environment.NewLine, sw.ToString()); } } finally { Console.SetOut(originalOut); } }
[Fact] public void TestPrintArrayWithSingleElementPrintsCorrectly() { var originalOut = Console.Out; try { using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_28.PrintArray(new int[] { 5 }); Assert.Equal("5" + Environment.NewLine, sw.ToString()); } } finally { Console.SetOut(originalOut); } }
[Fact] public void TestPrintArrayWithEmptyArrayPrintsNewline() { var originalOut = Console.Out; try { using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_28.PrintArray(new int[0]); Assert.Equal(Environment.NewLine, sw.ToString()); } } finally { Console.SetOut(originalOut); } }
[Fact] public void TestPrintArrayThrowsNullReferenceExceptionOnNullInput() { Assert.Throws<NullReferenceException>(() => Method_id_28.PrintArray(null)); }

    }
}
