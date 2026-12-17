using Xunit;

namespace focal.Tests
{
    public class Method_id_490Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestMinimumIntegerInputWritesOne() { var sut = new Method_id_490(); var originalOutput = System.Console.Out; var output = new System.IO.StringWriter(); System.Console.SetOut(output); try { try { sut.BusinessLogic(int.MinValue); } catch (System.InvalidOperationException) { } Xunit.Assert.Equal("1" + System.Environment.NewLine, output.ToString()); } finally { System.Console.SetOut(originalOutput); output.Dispose(); } }
[Fact] void TestZeroInputWritesOne() { var sut = new Method_id_490(); var originalOutput = System.Console.Out; var output = new System.IO.StringWriter(); System.Console.SetOut(output); try { try { sut.BusinessLogic(0); } catch (System.InvalidOperationException) { } Xunit.Assert.Equal("1" + System.Environment.NewLine, output.ToString()); } finally { System.Console.SetOut(originalOutput); output.Dispose(); } }
[Fact] void TestOneInputWritesOne() { var sut = new Method_id_490(); var originalOutput = System.Console.Out; var output = new System.IO.StringWriter(); System.Console.SetOut(output); try { try { sut.BusinessLogic(1); } catch (System.InvalidOperationException) { } Xunit.Assert.Equal("1" + System.Environment.NewLine, output.ToString()); } finally { System.Console.SetOut(originalOutput); output.Dispose(); } }
[Fact] void TestFiveInputWritesOneHundredTwenty() { var sut = new Method_id_490(); var originalOutput = System.Console.Out; var output = new System.IO.StringWriter(); System.Console.SetOut(output); try { try { sut.BusinessLogic(5); } catch (System.InvalidOperationException) { } Xunit.Assert.Equal("120" + System.Environment.NewLine, output.ToString()); } finally { System.Console.SetOut(originalOutput); output.Dispose(); } }
[Fact] void TestTwentyOneInputUsesBigInteger() { var sut = new Method_id_490(); var originalOutput = System.Console.Out; var output = new System.IO.StringWriter(); System.Console.SetOut(output); try { try { sut.BusinessLogic(21); } catch (System.InvalidOperationException) { } Xunit.Assert.Equal("51090942171709440000" + System.Environment.NewLine, output.ToString()); } finally { System.Console.SetOut(originalOutput); output.Dispose(); } }

    }
}
