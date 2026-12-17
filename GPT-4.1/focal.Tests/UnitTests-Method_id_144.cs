using Xunit;

namespace focal.Tests
{
    public class Method_id_144Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOutputMatrixWithEmptyMatrix() { var matrix = new int[0,0]; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_144.OutputMatrix(matrix); var expected = System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, sw.ToString()); } }
[Fact] public void TestOutputMatrixWithSingleElement() { var matrix = new int[1,1]; matrix[0,0] = 42; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_144.OutputMatrix(matrix); var expected = " 42" + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, sw.ToString()); } }
[Fact] public void TestOutputMatrixWithRectangularMatrix() { var matrix = new int[2,3] { {1,2,3}, {4,5,6} }; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_144.OutputMatrix(matrix); var expected = " 1 2 3" + System.Environment.NewLine + " 4 5 6" + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, sw.ToString()); } }
[Fact] public void TestOutputMatrixWithNegativeValues() { var matrix = new int[2,2] { {-1,-2},{-3,-4} }; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_144.OutputMatrix(matrix); var expected = " -1 -2" + System.Environment.NewLine + " -3 -4" + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, sw.ToString()); } }

    }
}
