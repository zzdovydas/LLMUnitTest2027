using Xunit;

namespace focal.Tests
{
    public class Method_id_134Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPopulateMatrixPopulatesMatrixWithGivenInput() { var matrix = new double[2, 2]; var input = new System.IO.StringReader("1\n2\n3\n4\n"); var output = new System.IO.StringWriter(); var originalIn = Console.In; var originalOut = Console.Out; try { Console.SetIn(input); Console.SetOut(output); var result = Method_id_134.populateMatrix(matrix, 2, 2, 1); Assert.Equal(1, result[0,0]); Assert.Equal(2, result[0,1]); Assert.Equal(3, result[1,0]); Assert.Equal(4, result[1,1]); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }
[Fact] public void TestPopulateMatrixWithZeroRowsDoesNotChangeMatrix() { var matrix = new double[0, 2]; var input = new System.IO.StringReader(""); var output = new System.IO.StringWriter(); var originalIn = Console.In; var originalOut = Console.Out; try { Console.SetIn(input); Console.SetOut(output); var result = Method_id_134.populateMatrix(matrix, 0, 2, 1); Assert.Equal(matrix, result); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }
[Fact] public void TestPopulateMatrixWithZeroColumnsDoesNotChangeMatrix() { var matrix = new double[2, 0]; var input = new System.IO.StringReader(""); var output = new System.IO.StringWriter(); var originalIn = Console.In; var originalOut = Console.Out; try { Console.SetIn(input); Console.SetOut(output); var result = Method_id_134.populateMatrix(matrix, 2, 0, 1); Assert.Equal(matrix, result); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }
[Fact] public void TestPopulateMatrixWithSingleElement() { var matrix = new double[1, 1]; var input = new System.IO.StringReader("7\n"); var output = new System.IO.StringWriter(); var originalIn = Console.In; var originalOut = Console.Out; try { Console.SetIn(input); Console.SetOut(output); var result = Method_id_134.populateMatrix(matrix, 1, 1, 1); Assert.Equal(7, result[0,0]); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }
[Fact] public void TestPopulateMatrixThrowsFormatExceptionForInvalidInput() { var matrix = new double[1, 1]; var input = new System.IO.StringReader("notadouble\n"); var output = new System.IO.StringWriter(); var originalIn = Console.In; var originalOut = Console.Out; try { Console.SetIn(input); Console.SetOut(output); Assert.Throws<FormatException>(() => Method_id_134.populateMatrix(matrix, 1, 1, 1)); } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }

    }
}
