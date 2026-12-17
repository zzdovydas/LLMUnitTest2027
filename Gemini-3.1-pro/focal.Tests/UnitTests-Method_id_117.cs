using Xunit;

namespace focal.Tests
{
    public class Method_id_117Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetMatrExcludingFirstRowAndColumn() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] { 1, 2, 3 }, new double[] { 4, 5, 6 }, new double[] { 7, 8, 9 } }; double[][] p = new double[][] { new double[2], new double[2] }; obj.GetMatr(mas, p, 0, 0, 3); Assert.Equal(5, p[0][0]); Assert.Equal(6, p[0][1]); Assert.Equal(8, p[1][0]); Assert.Equal(9, p[1][1]); }
[Fact] public void TestGetMatrExcludingMiddleRowAndColumn() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] { 1, 2, 3 }, new double[] { 4, 5, 6 }, new double[] { 7, 8, 9 } }; double[][] p = new double[][] { new double[2], new double[2] }; obj.GetMatr(mas, p, 1, 1, 3); Assert.Equal(1, p[0][0]); Assert.Equal(3, p[0][1]); Assert.Equal(7, p[1][0]); Assert.Equal(9, p[1][1]); }
[Fact] public void TestGetMatrExcludingLastRowAndColumn() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] { 1, 2, 3 }, new double[] { 4, 5, 6 }, new double[] { 7, 8, 9 } }; double[][] p = new double[][] { new double[2], new double[2] }; obj.GetMatr(mas, p, 2, 2, 3); Assert.Equal(1, p[0][0]); Assert.Equal(2, p[0][1]); Assert.Equal(4, p[1][0]); Assert.Equal(5, p[1][1]); }
[Fact] public void TestGetMatrSizeTwo() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] { 1, 2 }, new double[] { 3, 4 } }; double[][] p = new double[][] { new double[1] }; obj.GetMatr(mas, p, 0, 1, 2); Assert.Equal(3, p[0][0]); }
[Fact] public void TestGetMatrSizeOne() { var obj = new Method_id_117(); double[][] mas = new double[][] { new double[] { 1 } }; double[][] p = new double[0][]; obj.GetMatr(mas, p, 0, 0, 1); Assert.Empty(p); }

    }
}
