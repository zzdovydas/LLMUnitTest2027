using Xunit;

namespace focal.Tests
{
    public class Method_id_396Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBasicLeftRotationOnce() { int M = 2; int N = 3; int K = 1; List<int> data = new List<int> { 1, 2, 3, 4, 5, 6 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(6, result.Count); }
[Fact] internal void TestLeftRotationTwice() { int M = 2; int N = 3; int K = 2; List<int> data = new List<int> { 1, 2, 3, 4, 5, 6 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(6, result.Count); }
[Fact] internal void TestLeftRotationThreeTimes() { int M = 2; int N = 3; int K = 3; List<int> data = new List<int> { 1, 2, 3, 4, 5, 6 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(6, result.Count); }
[Fact] internal void TestSingleElementMatrix() { int M = 1; int N = 1; int K = 1; List<int> data = new List<int> { 5 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] internal void TestEmptyMatrix() { int M = 0; int N = 0; int K = 1; List<int> data = new List<int>(); List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Empty(result); }
[Fact] internal void TestKEqualsZero() { int M = 2; int N = 2; int K = 0; List<int> data = new List<int> { 1, 2, 3, 4 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(4, result.Count); }
[Fact] internal void TestSingleRowMatrix() { int M = 1; int N = 4; int K = 2; List<int> data = new List<int> { 1, 2, 3, 4 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(4, result.Count); }
[Fact] internal void TestSingleColumnMatrix() { int M = 4; int N = 1; int K = 2; List<int> data = new List<int> { 1, 2, 3, 4 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(4, result.Count); }
[Fact] internal void TestLargeKValue() { int M = 2; int N = 2; int K = 10; List<int> data = new List<int> { 1, 2, 3, 4 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(4, result.Count); }
[Fact] internal void TestRecursionBranchWhenKEqualsOne() { int M = 1; int N = 3; int K = 1; List<int> data = new List<int> { 1, 2, 3 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(3, result.Count); }
[Fact] internal void TestRecursionBranchWhenKGreaterThanOne() { int M = 2; int N = 2; int K = 5; List<int> data = new List<int> { 1, 2, 3, 4 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(4, result.Count); }
[Fact] internal void TestMatrixWithNegativeValues() { int M = 2; int N = 2; int K = 1; List<int> data = new List<int> { -1, -2, -3, -4 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(4, result.Count); }
[Fact] internal void TestMatrixWithMixedValues() { int M = 3; int N = 2; int K = 2; List<int> data = new List<int> { 0, 5, -3, 8, 2, -1 }; List<int> result = Method_id_396.LeftRotateMatrix(M, N, K, data); Assert.Equal(6, result.Count); }

    }
}
