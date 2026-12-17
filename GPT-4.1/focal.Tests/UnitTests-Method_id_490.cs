using Xunit;

namespace focal.Tests
{
    public class Method_id_490Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BusinessLogicWithZeroPrintsOne() { var instance = new Method_id_490(); using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); using (var sr = new System.IO.StringReader("\n")) { Console.SetIn(sr); instance.BusinessLogic(0); var result = sw.ToString().Trim(); Assert.Equal("1", result); } } }
[Fact] public void BusinessLogicWithPositiveInputPrintsFactorial() { var instance = new Method_id_490(); using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); using (var sr = new System.IO.StringReader("\n")) { Console.SetIn(sr); instance.BusinessLogic(5); var result = sw.ToString().Trim(); Assert.Equal("120", result); } } }
[Fact] public void BusinessLogicWithOnePrintsOne() { var instance = new Method_id_490(); using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); using (var sr = new System.IO.StringReader("\n")) { Console.SetIn(sr); instance.BusinessLogic(1); var result = sw.ToString().Trim(); Assert.Equal("1", result); } } }

    }
}
