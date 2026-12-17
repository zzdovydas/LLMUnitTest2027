using Xunit;

namespace focal.Tests
{
    public class Method_id_117Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetMatrCopiesCorrectSubmatrix() {
    var method = new Method_id_117();
    double[][] mas = new double[][]
    {
        new double[] { 1, 2, 3 },
        new double[] { 4, 5, 6 },
        new double[] { 7, 8, 9 }
    };
    double[][] p = new double[2][] { new double[2], new double[2] };
    method.GetMatr(mas, p, 0, 0, 3);
    Assert.Equal(5, p[0][0]);
    Assert.Equal(6, p[0][1]);
    Assert.Equal(8, p[1][0]);
    Assert.Equal(9, p[1][1]);
}
[Fact] public void TestGetMatrSecondRowSecondColumnRemoval() {
    var method = new Method_id_117();
    double[][] mas = new double[][]
    {
        new double[] { 1, 2, 3 },
        new double[] { 4, 5, 6 },
        new double[] { 7, 8, 9 }
    };
    double[][] p = new double[2][] { new double[2], new double[2] };
    method.GetMatr(mas, p, 1, 1, 3);
    Assert.Equal(1, p[0][0]);
    Assert.Equal(3, p[0][1]);
    Assert.Equal(7, p[1][0]);
    Assert.Equal(9, p[1][1]);
}
[Fact] public void TestGetMatrLastRowLastColumnRemoval() {
    var method = new Method_id_117();
    double[][] mas = new double[][]
    {
        new double[] { 1, 2, 3 },
        new double[] { 4, 5, 6 },
        new double[] { 7, 8, 9 }
    };
    double[][] p = new double[2][] { new double[2], new double[2] };
    method.GetMatr(mas, p, 2, 2, 3);
    Assert.Equal(1, p[0][0]);
    Assert.Equal(2, p[0][1]);
    Assert.Equal(4, p[1][0]);
    Assert.Equal(5, p[1][1]);
}
[Fact] public void TestGetMatrWorksWithTwoByTwoMatrix() {
    var method = new Method_id_117();
    double[][] mas = new double[][]
    {
        new double[] { 10, 20 },
        new double[] { 30, 40 }
    };
    double[][] p = new double[1][] { new double[1] };
    method.GetMatr(mas, p, 0, 0, 2);
    Assert.Equal(40, p[0][0]);
}
[Fact] public void TestGetMatrSingleElementMatrix() {
    var method = new Method_id_117();
    double[][] mas = new double[][]
    {
        new double[] { 99 }
    };
    double[][] p = new double[0][] { };
    method.GetMatr(mas, p, 0, 0, 1);
    Assert.Empty(p);
}
[Fact] public void TestGetMatrHandlesNegativeIndices() {
    var method = new Method_id_117();
    double[][] mas = new double[][]
    {
        new double[] { 1, 2, 3 },
        new double[] { 4, 5, 6 },
        new double[] { 7, 8, 9 }
    };
    double[][] p = new double[2][] { new double[2], new double[2] };
    Assert.ThrowsAny<IndexOutOfRangeException>(() => method.GetMatr(mas, p, -1, 0, 3));
}
[Fact] public void TestGetMatrHandlesOutOfBoundsIndices() {
    var method = new Method_id_117();
    double[][] mas = new double[][]
    {
        new double[] { 1, 2, 3 },
        new double[] { 4, 5, 6 },
        new double[] { 7, 8, 9 }
    };
    double[][] p = new double[2][] { new double[2], new double[2] };
    Assert.ThrowsAny<IndexOutOfRangeException>(() => method.GetMatr(mas, p, 3, 1, 3));
    Assert.ThrowsAny<IndexOutOfRangeException>(() => method.GetMatr(mas, p, 1, 3, 3));
}

    }
}
