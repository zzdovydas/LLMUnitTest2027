using Xunit;

namespace focal.Tests
{
    public class Method_id_144Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void OutputMatrixEmptyMatrixPrintsOneNewLine() { var stringWriter = new System.IO.StringWriter(); var originalConsoleOut = System.Console.Out; try { System.Console.SetOut(stringWriter); int[,] matrix = new int[0, 0]; Method_id_144.OutputMatrix(matrix); string expectedOutput = System.Environment.NewLine; Xunit.Assert.Equal(expectedOutput, stringWriter.ToString()); } finally { System.Console.SetOut(originalConsoleOut); } }
[Fact] public void OutputMatrixOneByOneMatrixPrintsCorrectly() { var stringWriter = new System.IO.StringWriter(); var originalConsoleOut = System.Console.Out; try { System.Console.SetOut(stringWriter); int[,] matrix = new int[,] { { 5 } }; Method_id_144.OutputMatrix(matrix); string expectedOutput = " 5" + System.Environment.NewLine + System.Environment.NewLine; Xunit.Assert.Equal(expectedOutput, stringWriter.ToString()); } finally { System.Console.SetOut(originalConsoleOut); } }
[Fact] public void OutputMatrixTwoByTwoMatrixPrintsCorrectly() { var stringWriter = new System.IO.StringWriter(); var originalConsoleOut = System.Console.Out; try { System.Console.SetOut(stringWriter); int[,] matrix = new int[,] { { 1, 2 }, { 3, 4 } }; Method_id_144.OutputMatrix(matrix); string expectedOutput = " 1 2" + System.Environment.NewLine + " 3 4" + System.Environment.NewLine + System.Environment.NewLine; Xunit.Assert.Equal(expectedOutput, stringWriter.ToString()); } finally { System.Console.SetOut(originalConsoleOut); } }
[Fact] public void OutputMatrixTwoByThreeMatrixPrintsCorrectly() { var stringWriter = new System.IO.StringWriter(); var originalConsoleOut = System.Console.Out; try { System.Console.SetOut(stringWriter); int[,] matrix = new int[,] { { 1, 2, 3 }, { 4, 5, 6 } }; Method_id_144.OutputMatrix(matrix); string expectedOutput = " 1 2 3" + System.Environment.NewLine + " 4 5 6" + System.Environment.NewLine + System.Environment.NewLine; Xunit.Assert.Equal(expectedOutput, stringWriter.ToString()); } finally { System.Console.SetOut(originalConsoleOut); } }
[Fact] public void OutputMatrixThreeByTwoMatrixPrintsCorrectly() { var stringWriter = new System.IO.StringWriter(); var originalConsoleOut = System.Console.Out; try { System.Console.SetOut(stringWriter); int[,] matrix = new int[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } }; Method_id_144.OutputMatrix(matrix); string expectedOutput = " 1 2" + System.Environment.NewLine + " 3 4" + System.Environment.NewLine + " 5 6" + System.Environment.NewLine + System.Environment.NewLine; Xunit.Assert.Equal(expectedOutput, stringWriter.ToString()); } finally { System.Console.SetOut(originalConsoleOut); } }

    }
}
