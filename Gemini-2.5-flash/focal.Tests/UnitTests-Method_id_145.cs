using Xunit;

namespace focal.Tests
{
    public class Method_id_145Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void InputMatrixRandomGenerationFillsMatrixWithExpectedRange() { using var stringWriter = new System.IO.StringWriter(); using var stringReader = new System.IO.StringReader("1" + System.Environment.NewLine); var originalConsoleOut = System.Console.Out; var originalConsoleIn = System.Console.In; try { System.Console.SetOut(stringWriter); System.Console.SetIn(stringReader); int rows = 3; int cols = 4; int[,] matrix = new int[rows, cols]; Method_id_145.InputMatrix(ref matrix); for (int i = 0; i < rows; i++) { for (int j = 0; j < cols; j++) { Xunit.Assert.True(matrix[i, j] >= -9 && matrix[i, j] <= 9, $"Element at [{i},{j}] was out of range: {matrix[i, j]}"); } } } finally { System.Console.SetOut(originalConsoleOut); System.Console.SetIn(originalConsoleIn); } }
[Fact] public void InputMatrixManualInputFillsMatrixWithProvidedValues() { using var stringWriter = new System.IO.StringWriter(); var inputValues = new int[,] { { 10, 20 }, { 30, 40 } }; int rows = inputValues.GetLength(0); int cols = inputValues.GetLength(1); var stringBuilder = new System.Text.StringBuilder(); stringBuilder.AppendLine("0"); for (int i = 0; i < rows; i++) { for (int j = 0; j < cols; j++) { stringBuilder.AppendLine(inputValues[i, j].ToString()); } } using var stringReader = new System.IO.StringReader(stringBuilder.ToString()); var originalConsoleOut = System.Console.Out; var originalConsoleIn = System.Console.In; try { System.Console.SetOut(stringWriter); System.Console.SetIn(stringReader); int[,] matrix = new int[rows, cols]; Method_id_145.InputMatrix(ref matrix); for (int i = 0; i < rows; i++) { for (int j = 0; j < cols; j++) { Xunit.Assert.Equal(inputValues[i, j], matrix[i, j]); } } } finally { System.Console.SetOut(originalConsoleOut); System.Console.SetIn(originalConsoleIn); } }

    }
}
