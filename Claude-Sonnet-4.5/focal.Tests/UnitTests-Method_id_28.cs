using Xunit;

namespace focal.Tests
{
    public class Method_id_28Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleElementArrayPrintsCorrectly() { var output = new System.IO.StringWriter(); Console.SetOut(output); int[] inputArray = new int[] { 5 }; Method_id_28.PrintArray(inputArray); string result = output.ToString(); Assert.Equal("5" + Environment.NewLine, result); }
[Fact] internal void TestTwoElementArrayPrintsWithComma() { var output = new System.IO.StringWriter(); Console.SetOut(output); int[] inputArray = new int[] { 1, 2 }; Method_id_28.PrintArray(inputArray); string result = output.ToString(); Assert.Equal("1, 2" + Environment.NewLine, result); }
[Fact] internal void TestMultipleElementArrayPrintsCorrectly() { var output = new System.IO.StringWriter(); Console.SetOut(output); int[] inputArray = new int[] { 1, 2, 3, 4, 5 }; Method_id_28.PrintArray(inputArray); string result = output.ToString(); Assert.Equal("1, 2, 3, 4, 5" + Environment.NewLine, result); }
[Fact] internal void TestArrayWithNegativeNumbers() { var output = new System.IO.StringWriter(); Console.SetOut(output); int[] inputArray = new int[] { -1, -2, -3 }; Method_id_28.PrintArray(inputArray); string result = output.ToString(); Assert.Equal("-1, -2, -3" + Environment.NewLine, result); }
[Fact] internal void TestArrayWithZeros() { var output = new System.IO.StringWriter(); Console.SetOut(output); int[] inputArray = new int[] { 0, 0, 0 }; Method_id_28.PrintArray(inputArray); string result = output.ToString(); Assert.Equal("0, 0, 0" + Environment.NewLine, result); }
[Fact] internal void TestArrayWithMixedPositiveAndNegative() { var output = new System.IO.StringWriter(); Console.SetOut(output); int[] inputArray = new int[] { -5, 10, -15, 20 }; Method_id_28.PrintArray(inputArray); string result = output.ToString(); Assert.Equal("-5, 10, -15, 20" + Environment.NewLine, result); }
[Fact] internal void TestEmptyArrayPrintsNewLineOnly() { var output = new System.IO.StringWriter(); Console.SetOut(output); int[] inputArray = new int[] { }; Method_id_28.PrintArray(inputArray); string result = output.ToString(); Assert.Equal(Environment.NewLine, result); }

    }
}
