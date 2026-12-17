using Xunit;

namespace focal.Tests
{
    public class Method_id_11Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainExecutesSortingAndOutputsToConsole() { var originalOut = Console.Out; var originalIn = Console.In; try { using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); using (var sr = new System.IO.StringReader(string.Empty)) { Console.SetIn(sr); try { Method_id_11.Main(new string[0]); } catch (System.InvalidOperationException) { } var result = sw.ToString(); Assert.Contains("Number set before sorting...", result); Assert.Contains("Pass 0 : ", result); Assert.Contains("Number set after sorting...", result); } } } finally { Console.SetOut(originalOut); Console.SetIn(originalIn); } }

    }
}
