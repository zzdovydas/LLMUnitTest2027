using Xunit;

namespace focal.Tests
{
    public class Method_id_29Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MainPrintsSortedArraySuccessfully() { var originalOut = System.Console.Out; using (var sw = new System.IO.StringWriter()) { System.Console.SetOut(sw); try { Method_id_29.Main(new string[0]); var result = sw.ToString().Replace(System.Environment.NewLine, "\n"); var expected = "Original array :\n98 43 33 67 44 12 \nSorted array :\n12 33 43 44 67 98 \n"; Xunit.Assert.Equal(expected, result); } finally { System.Console.SetOut(originalOut); } } }
[Fact] public void MainWithNullArgsDoesNotThrow() { var originalOut = System.Console.Out; using (var sw = new System.IO.StringWriter()) { System.Console.SetOut(sw); try { Method_id_29.Main(null); Xunit.Assert.True(sw.ToString().Length > 0); } finally { System.Console.SetOut(originalOut); } } }

    }
}
