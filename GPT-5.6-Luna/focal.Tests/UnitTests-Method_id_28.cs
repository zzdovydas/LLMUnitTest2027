using Xunit;

namespace focal.Tests
{
    public class Method_id_28Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrintArrayWritesCommaSeparatedValues() { var inputArray = new[] { 1, 2, 3 }; var output = new System.IO.StringWriter(); var originalOutput = System.Console.Out; System.Console.SetOut(output); try { Method_id_28.PrintArray(inputArray); } finally { System.Console.SetOut(originalOutput); } Assert.Equal("1, 2, 3" + System.Environment.NewLine, output.ToString()); }
[Fact] public void TestPrintArrayWritesSingleValueWithoutSeparator() { var inputArray = new[] { 42 }; var output = new System.IO.StringWriter(); var originalOutput = System.Console.Out; System.Console.SetOut(output); try { Method_id_28.PrintArray(inputArray); } finally { System.Console.SetOut(originalOutput); } Assert.Equal("42" + System.Environment.NewLine, output.ToString()); }
[Fact] public void TestPrintArrayWritesNewLineForEmptyArray() { var inputArray = System.Array.Empty<int>(); var output = new System.IO.StringWriter(); var originalOutput = System.Console.Out; System.Console.SetOut(output); try { Method_id_28.PrintArray(inputArray); } finally { System.Console.SetOut(originalOutput); } Assert.Equal(System.Environment.NewLine, output.ToString()); }
[Fact] public void TestPrintArrayOmitsSeparatorsBeforeValuesEqualToLastValue() { var inputArray = new[] { 1, 2, 1 }; var output = new System.IO.StringWriter(); var originalOutput = System.Console.Out; System.Console.SetOut(output); try { Method_id_28.PrintArray(inputArray); } finally { System.Console.SetOut(originalOutput); } Assert.Equal("12, 1" + System.Environment.NewLine, output.ToString()); }
[Fact] public void TestPrintArrayThrowsForNullArray() { Assert.Throws<System.NullReferenceException>(() => Method_id_28.PrintArray(null)); }

    }
}
