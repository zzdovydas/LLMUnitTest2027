using Xunit;

namespace focal.Tests
{
    public class Method_id_28Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PrintArrayEmptyArrayPrintsNewLine() { var stringWriter = new StringWriter(); Console.SetOut(stringWriter); int[] inputArray = new int[] {}; Method_id_28.PrintArray(inputArray); string expectedOutput = Environment.NewLine; Assert.Equal(expectedOutput, stringWriter.ToString()); }
[Fact] public void PrintArraySingleElementArrayPrintsElementAndNewLine() { var stringWriter = new StringWriter(); Console.SetOut(stringWriter); int[] inputArray = new int[] { 10 }; Method_id_28.PrintArray(inputArray); string expectedOutput = "10" + Environment.NewLine; Assert.Equal(expectedOutput, stringWriter.ToString()); }
[Fact] public void PrintArrayMultipleElementsArrayPrintsCommaSeparatedAndNewLine() { var stringWriter = new StringWriter(); Console.SetOut(stringWriter); int[] inputArray = new int[] { 1, 2, 3 }; Method_id_28.PrintArray(inputArray); string expectedOutput = "1, 2, 3" + Environment.NewLine; Assert.Equal(expectedOutput, stringWriter.ToString()); }
[Fact] public void PrintArrayNegativeElementsPrintsCorrectly() { var stringWriter = new StringWriter(); Console.SetOut(stringWriter); int[] inputArray = new int[] { -5, 0, 5 }; Method_id_28.PrintArray(inputArray); string expectedOutput = "-5, 0, 5" + Environment.NewLine; Assert.Equal(expectedOutput, stringWriter.ToString()); }

    }
}
