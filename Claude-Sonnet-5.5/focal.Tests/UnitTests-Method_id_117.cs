using Xunit;

namespace focal.Tests
{
    public class Method_id_117Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRemoveMiddleRowAndColumn() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] {1,2,3}, new double[] {4,5,6}, new double[] {7,8,9} }; double[][] p = new double[][] { new double[2], new double[2] }; obj.GetMatr(mas, p, 1, 1, 3); Assert.Equal(1, p[0][0]); Assert.Equal(3, p[0][1]); Assert.Equal(7, p[1][0]); Assert.Equal(9, p[1][1]); }
[Fact] public void TestRemoveFirstRowAndFirstColumn() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] {1,2,3}, new double[] {4,5,6}, new double[] {7,8,9} }; double[][] p = new double[][] { new double[2], new double[2] }; obj.GetMatr(mas, p, 0, 0, 3); Assert.Equal(5, p[0][0]); Assert.Equal(6, p[0][1]); Assert.Equal(8, p[1][0]); Assert.Equal(9, p[1][1]); }
[Fact] public void TestRemoveLastRowAndLastColumn() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] {1,2,3}, new double[] {4,5,6}, new double[] {7,8,9} }; double[][] p = new double[][] { new double[2], new double[2] }; obj.GetMatr(mas, p, 2, 2, 3); Assert.Equal(1, p[0][0]); Assert.Equal(2, p[0][1]); Assert.Equal(4, p[1][0]); Assert.Equal(5, p[1][1]); }
[Fact] public void TestRemoveFirstRowLastColumn() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] {1,2,3}, new double[] {4,5,6}, new double[] {7,8,9} }; double[][] p = new double[][] { new double[2], new double[2] }; obj.GetMatr(mas, p, 0, 2, 3); Assert.Equal(4, p[0][0]); Assert.Equal(5, p[0][1]); Assert.Equal(7, p[1][0]); Assert.Equal(8, p[1][1]); }
[Fact] public void TestSizeOneMatrixNoIterations() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] {5} }; double[][] p = new double[][] { new double[0] }; obj.GetMatr(mas, p, 0, 0, 1); Assert.Empty(p[0]); }
[Fact] public void TestTwoByTwoMatrix() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] {1,2}, new double[] {3,4} }; double[][] p = new double[][] { new double[1] }; obj.GetMatr(mas, p, 0, 1, 2); Assert.Equal(3, p[0][0]); }
[Fact] public void TestIndicesOutOfRangeKeepsTopLeftSubmatrix() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] {1,2,3}, new double[] {4,5,6}, new double[] {7,8,9} }; double[][] p = new double[][] { new double[2], new double[2] }; obj.GetMatr(mas, p, 5, 5, 3); Assert.Equal(1, p[0][0]); Assert.Equal(2, p[0][1]); Assert.Equal(4, p[1][0]); Assert.Equal(5, p[1][1]); }

    }
}
