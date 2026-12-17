using Xunit;

namespace focal.Tests
{
    public class Method_id_138Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSquareMatrixTranspose() { int[,] input = new int[,] { {1,2},{3,4} }; int[,] expected = new int[,] { {1,3},{2,4} }; int[,] result = Method_id_138.Transpose(input); Assert.Equal(expected, result); }
[Fact] public void TestRectangularMatrixTranspose() { int[,] input = new int[,] { {1,2,3},{4,5,6} }; int[,] expected = new int[,] { {1,4}, {2,5}, {3,6} }; int[,] result = Method_id_138.Transpose(input); Assert.Equal(expected, result); }
[Fact] public void TestSingleRowMatrix() { int[,] input = new int[,] { {1,2,3} }; int[,] expected = new int[,] { {1}, {2}, {3} }; int[,] result = Method_id_138.Transpose(input); Assert.Equal(expected, result); }
[Fact] public void TestSingleColumnMatrix() { int[,] input = new int[,] { {1}, {2}, {3} }; int[,] expected = new int[,] { {1,2,3} }; int[,] result = Method_id_138.Transpose(input); Assert.Equal(expected, result); }
[Fact] public void TestOneElementMatrix() { int[,] input = new int[,] { {42} }; int[,] expected = new int[,] { {42} }; int[,] result = Method_id_138.Transpose(input); Assert.Equal(expected, result); }
[Fact] public void TestZeroSizedMatrixThrowsException() { int[,] input = new int[0,0]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_138.Transpose(input)); }

    }
}
