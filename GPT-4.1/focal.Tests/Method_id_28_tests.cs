using Xunit;

namespace focal.Tests
{
    public class Method_id_28Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayDoesNothing() { var inputArray = new int[0]; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_28.PrintArray(inputArray); var output = sw.ToString(); Assert.Equal(System.Environment.NewLine, output); } }
[Fact] public void TestSingleElementArrayPrintsElementWithoutComma() { var inputArray = new int[] { 42 }; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_28.PrintArray(inputArray); var output = sw.ToString(); Assert.Equal("42" + System.Environment.NewLine, output); } }
[Fact] public void TestMultipleElementArrayPrintsCorrectlyWithCommas() { var inputArray = new int[] { 1, 2, 3 }; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_28.PrintArray(inputArray); var output = sw.ToString(); Assert.Equal("1, 2, 3" + System.Environment.NewLine, output); } }

    }
}
