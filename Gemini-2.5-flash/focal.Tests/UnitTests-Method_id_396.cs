using Xunit;

namespace focal.Tests
{
    public class Method_id_396Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLeftRotateMatrixEmptyInput() { var M = 0; var N = 1; var K = 1; var data = new System.Collections.Generic.List<int>(); var expected = new System.Collections.Generic.List<int>(); var actual = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(expected.Count, actual.Count); }
[Fact] public void TestLeftRotateMatrixSingleElement() { var M = 1; var N = 1; var K = 1; var data = new System.Collections.Generic.List<int> { 5 }; var expected = new System.Collections.Generic.List<int> { 5 }; var actual = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(expected.Count, actual.Count); Assert.Equal(expected[0], actual[0]); }
[Fact] public void TestLeftRotateMatrixSingleRowMultipleElementsK1() { var M = 1; var N = 3; var K = 1; var data = new System.Collections.Generic.List<int> { 1, 2, 3 }; var expected = new System.Collections.Generic.List<int> { 3, 2, 1 }; var actual = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(expected.Count, actual.Count); for (int i = 0; i < expected.Count; i++) { Assert.Equal(expected[i], actual[i]); } }
[Fact] public void TestLeftRotateMatrixMultipleRowsK1() { var M = 2; var N = 3; var K = 1; var data = new System.Collections.Generic.List<int> { 1, 2, 3, 4, 5, 6 }; var expected = new System.Collections.Generic.List<int> { 3, 2, 1, 6, 5, 4 }; var actual = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(expected.Count, actual.Count); for (int i = 0; i < expected.Count; i++) { Assert.Equal(expected[i], actual[i]); } }
[Fact] public void TestLeftRotateMatrixMultipleRotationsK2() { var M = 1; var N = 2; var K = 2; var data = new System.Collections.Generic.List<int> { 1, 2 }; var expected = new System.Collections.Generic.List<int> { 1, 2 }; var actual = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(expected.Count, actual.Count); for (int i = 0; i < expected.Count; i++) { Assert.Equal(expected[i], actual[i]); } }
[Fact] public void TestLeftRotateMatrixMultipleRotationsK3() { var M = 1; var N = 2; var K = 3; var data = new System.Collections.Generic.List<int> { 1, 2 }; var expected = new System.Collections.Generic.List<int> { 2, 1 }; var actual = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(expected.Count, actual.Count); for (int i = 0; i < expected.Count; i++) { Assert.Equal(expected[i], actual[i]); } }
[Fact] public void TestLeftRotateMatrixNIsOne() { var M = 2; var N = 1; var K = 1; var data = new System.Collections.Generic.List<int> { 1, 2, 3 }; var expected = new System.Collections.Generic.List<int> { 1, 2, 3 }; var actual = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(expected.Count, actual.Count); for (int i = 0; i < expected.Count; i++) { Assert.Equal(expected[i], actual[i]); } }
[Fact] public void TestLeftRotateMatrixDataCountNotMultipleOfNThrowsArgumentOutOfRangeException() { var M = 1; var N = 3; var K = 1; var data = new System.Collections.Generic.List<int> { 1, 2 }; Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_396.LeftRotateMatrix(M, N, K, data)); }

    }
}
