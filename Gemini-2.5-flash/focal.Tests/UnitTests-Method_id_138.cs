using Xunit;

namespace focal.Tests
{
    public class Method_id_138Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTransposeThrowsNullReferenceExceptionForNullInput() { int[,] input = null; Assert.Throws<NullReferenceException>(() => Method_id_138.Transpose(input)); }
[Fact] public void TestTransposeReturnsCorrectForZeroRows() { int[,] input = new int[0, 3]; int[,] expected = new int[3, 0]; int[,] actual = Method_id_138.Transpose(input); Assert.Equal(expected.GetLength(0), actual.GetLength(0)); Assert.Equal(expected.GetLength(1), actual.GetLength(1)); }
[Fact] public void TestTransposeReturnsCorrectForZeroColumns() { int[,] input = new int[3, 0]; int[,] expected = new int[0, 3]; int[,] actual = Method_id_138.Transpose(input); Assert.Equal(expected.GetLength(0), actual.GetLength(0)); Assert.Equal(expected.GetLength(1), actual.GetLength(1)); }
[Fact] public void TestTransposeReturnsCorrectForOneByOneMatrix() { int[,] input = { { 5 } }; int[,] expected = { { 5 } }; int[,] actual = Method_id_138.Transpose(input); Assert.Equal(expected.GetLength(0), actual.GetLength(0)); Assert.Equal(expected.GetLength(1), actual.GetLength(1)); Assert.Equal(expected[0, 0], actual[0, 0]); }
[Fact] public void TestTransposeReturnsCorrectForOneByThreeMatrix() { int[,] input = { { 1, 2, 3 } }; int[,] expected = { { 1 }, { 2 }, { 3 } }; int[,] actual = Method_id_138.Transpose(input); Assert.Equal(expected.GetLength(0), actual.GetLength(0)); Assert.Equal(expected.GetLength(1), actual.GetLength(1)); for (int i = 0; i < expected.GetLength(0); i++) { for (int j = 0; j < expected.GetLength(1); j++) { Assert.Equal(expected[i, j], actual[i, j]); } } }
[Fact] public void TestTransposeReturnsCorrectForThreeByOneMatrix() { int[,] input = { { 1 }, { 2 }, { 3 } }; int[,] expected = { { 1, 2, 3 } }; int[,] actual = Method_id_138.Transpose(input); Assert.Equal(expected.GetLength(0), actual.GetLength(0)); Assert.Equal(expected.GetLength(1), actual.GetLength(1)); for (int i = 0; i < expected.GetLength(0); i++) { for (int j = 0; j < expected.GetLength(1); j++) { Assert.Equal(expected[i, j], actual[i, j]); } } }
[Fact] public void TestTransposeReturnsCorrectForTwoByThreeMatrix() { int[,] input = { { 1, 2, 3 }, { 4, 5, 6 } }; int[,] expected = { { 1, 4 }, { 2, 5 }, { 3, 6 } }; int[,] actual = Method_id_138.Transpose(input); Assert.Equal(expected.GetLength(0), actual.GetLength(0)); Assert.Equal(expected.GetLength(1), actual.GetLength(1)); for (int i = 0; i < expected.GetLength(0); i++) { for (int j = 0; j < expected.GetLength(1); j++) { Assert.Equal(expected[i, j], actual[i, j]); } } }
[Fact] public void TestTransposeReturnsCorrectForTwoByTwoMatrix() { int[,] input = { { 1, 2 }, { 3, 4 } }; int[,] expected = { { 1, 3 }, { 2, 4 } }; int[,] actual = Method_id_138.Transpose(input); Assert.Equal(expected.GetLength(0), actual.GetLength(0)); Assert.Equal(expected.GetLength(1), actual.GetLength(1)); for (int i = 0; i < expected.GetLength(0); i++) { for (int j = 0; j < expected.GetLength(1); j++) { Assert.Equal(expected[i, j], actual[i, j]); } } }

    }
}
