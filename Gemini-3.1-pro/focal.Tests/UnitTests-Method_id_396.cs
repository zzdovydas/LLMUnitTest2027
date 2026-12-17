using Xunit;

namespace focal.Tests
{
    public class Method_id_396Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLeftRotateMatrixKIsOneReturnsRotatedData() { var data = new System.Collections.Generic.List<int> { 1, 2, 3 }; var expected = new System.Collections.Generic.List<int> { 3, 2, 1 }; var result = Method_id_396.LeftRotateMatrix(1, 3, 1, data); Assert.Equal(expected, result); }
[Fact] public void TestLeftRotateMatrixKIsTwoReturnsRecursivelyRotatedData() { var data = new System.Collections.Generic.List<int> { 1, 2, 3 }; var expected = new System.Collections.Generic.List<int> { 1, 2, 3 }; var result = Method_id_396.LeftRotateMatrix(1, 3, 2, data); Assert.Equal(expected, result); }
[Fact] public void TestLeftRotateMatrixEmptyListReturnsEmptyList() { var data = new System.Collections.Generic.List<int>(); var result = Method_id_396.LeftRotateMatrix(0, 0, 1, data); Assert.Empty(result); }
[Fact] public void TestLeftRotateMatrixSingleElementReturnsSameElement() { var data = new System.Collections.Generic.List<int> { 42 }; var expected = new System.Collections.Generic.List<int> { 42 }; var result = Method_id_396.LeftRotateMatrix(1, 1, 1, data); Assert.Equal(expected, result); }

    }
}
