using Xunit;

namespace focal.Tests
{
    public class Method_id_490Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBusinessLogicWithPositiveNumberOutputsFactorial() { var instance = new Method_id_490(); var originalOut = System.Console.Out; using var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); try { Assert.Throws<System.InvalidOperationException>(() => instance.BusinessLogic(5)); Assert.Equal("120", sw.ToString().Trim()); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void TestBusinessLogicWithZeroOutputsOne() { var instance = new Method_id_490(); var originalOut = System.Console.Out; using var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); try { Assert.Throws<System.InvalidOperationException>(() => instance.BusinessLogic(0)); Assert.Equal("1", sw.ToString().Trim()); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void TestBusinessLogicWithNegativeNumberOutputsOne() { var instance = new Method_id_490(); var originalOut = System.Console.Out; using var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); try { Assert.Throws<System.InvalidOperationException>(() => instance.BusinessLogic(-3)); Assert.Equal("1", sw.ToString().Trim()); } finally { System.Console.SetOut(originalOut); } }

    }
}
