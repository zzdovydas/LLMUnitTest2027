using Xunit;

namespace focal.Tests
{
    public class Method_id_490Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBusinessLogicWithZero() { var instance = new Method_id_490(); var originalOut = System.Console.Out; var stringWriter = new System.IO.StringWriter(); System.Console.SetOut(stringWriter); instance.BusinessLogic(0); var output = stringWriter.ToString(); System.Console.SetOut(originalOut); Assert.Contains("1", output); }
[Fact] internal void TestBusinessLogicWithOne() { var instance = new Method_id_490(); var originalOut = System.Console.Out; var stringWriter = new System.IO.StringWriter(); System.Console.SetOut(stringWriter); instance.BusinessLogic(1); var output = stringWriter.ToString(); System.Console.SetOut(originalOut); Assert.Contains("1", output); }
[Fact] internal void TestBusinessLogicWithPositiveNumber() { var instance = new Method_id_490(); var originalOut = System.Console.Out; var stringWriter = new System.IO.StringWriter(); System.Console.SetOut(stringWriter); instance.BusinessLogic(5); var output = stringWriter.ToString(); System.Console.SetOut(originalOut); Assert.Contains("120", output); }
[Fact] internal void TestBusinessLogicWithLargeNumber() { var instance = new Method_id_490(); var originalOut = System.Console.Out; var stringWriter = new System.IO.StringWriter(); System.Console.SetOut(stringWriter); instance.BusinessLogic(10); var output = stringWriter.ToString(); System.Console.SetOut(originalOut); Assert.Contains("3628800", output); }
[Fact] internal void TestBusinessLogicWithNegativeNumber() { var instance = new Method_id_490(); var originalOut = System.Console.Out; var stringWriter = new System.IO.StringWriter(); System.Console.SetOut(stringWriter); instance.BusinessLogic(-1); var output = stringWriter.ToString(); System.Console.SetOut(originalOut); Assert.Contains("1", output); }
[Fact] internal void TestBusinessLogicWithTwo() { var instance = new Method_id_490(); var originalOut = System.Console.Out; var stringWriter = new System.IO.StringWriter(); System.Console.SetOut(stringWriter); instance.BusinessLogic(2); var output = stringWriter.ToString(); System.Console.SetOut(originalOut); Assert.Contains("2", output); }

    }
}
