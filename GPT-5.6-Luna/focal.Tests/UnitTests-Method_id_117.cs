using Xunit;

namespace focal.Tests
{
    public class Method_id_117Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroSizeInputDoesNothing() { var source = new double[0][]; var target = new double[0][]; var sut = new Method_id_117(); sut.GetMatr(source, target, 0, 0, 0); Assert.Empty(target); }
[Fact] void TestOneSizeInputPreservesTarget() { var source = new double[][] { new double[] { 7d } }; var target = new double[][] { new double[] { 42d } }; var sut = new Method_id_117(); sut.GetMatr(source, target, 0, 0, 1); Assert.Equal(42d, target[0][0]); }
[Fact] void TestRemovesFirstRowAndFirstColumn() { var source = new double[][] { new double[] { 1d, 2d, 3d }, new double[] { 4d, 5d, 6d }, new double[] { 7d, 8d, 9d } }; var target = new double[][] { new double[2], new double[2] }; var sut = new Method_id_117(); sut.GetMatr(source, target, 0, 0, 3); Assert.Equal(5d, target[0][0]); Assert.Equal(6d, target[0][1]); Assert.Equal(8d, target[1][0]); Assert.Equal(9d, target[1][1]); }
[Fact] void TestRemovesMiddleRowAndLastColumn() { var source = new double[][] { new double[] { 1d, 2d, 3d, 4d }, new double[] { 5d, 6d, 7d, 8d }, new double[] { 9d, 10d, 11d, 12d }, new double[] { 13d, 14d, 15d, 16d } }; var target = new double[][] { new double[3], new double[3], new double[3] }; var sut = new Method_id_117(); sut.GetMatr(source, target, 1, 3, 4); Assert.Equal(1d, target[0][0]); Assert.Equal(2d, target[0][1]); Assert.Equal(3d, target[0][2]); Assert.Equal(9d, target[1][0]); Assert.Equal(10d, target[1][1]); Assert.Equal(11d, target[1][2]); Assert.Equal(13d, target[2][0]); Assert.Equal(14d, target[2][1]); Assert.Equal(15d, target[2][2]); }
[Fact] void TestRemovesLastRowAndFirstColumn() { var source = new double[][] { new double[] { 1d, 2d, 3d }, new double[] { 4d, 5d, 6d }, new double[] { 7d, 8d, 9d } }; var target = new double[][] { new double[2], new double[2] }; var sut = new Method_id_117(); sut.GetMatr(source, target, 2, 0, 3); Assert.Equal(2d, target[0][0]); Assert.Equal(3d, target[0][1]); Assert.Equal(5d, target[1][0]); Assert.Equal(6d, target[1][1]); }
[Fact] void TestRemovesLastRowAndLastColumn() { var source = new double[][] { new double[] { 1d, 2d, 3d }, new double[] { 4d, 5d, 6d }, new double[] { 7d, 8d, 9d } }; var target = new double[][] { new double[2], new double[2] }; var sut = new Method_id_117(); sut.GetMatr(source, target, 2, 2, 3); Assert.Equal(1d, target[0][0]); Assert.Equal(2d, target[0][1]); Assert.Equal(4d, target[1][0]); Assert.Equal(5d, target[1][1]); }

    }
}
