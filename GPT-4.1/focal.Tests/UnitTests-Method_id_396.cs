using Xunit;

namespace focal.Tests
{
    public class Method_id_396Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleRotation3x3Matrix() { var data = new List<int> { 1,2,3,4,5,6,7,8,9 }; var expected = new List<int> { 3,2,1,6,5,4,9,8,7 }; var result = Method_id_396.LeftRotateMatrix(3, 3, 1, data.ToList(), 1); Assert.Equal(expected, result); }
[Fact] public void TestMultipleRotations3x3Matrix() { var data = new List<int> { 1,2,3,4,5,6,7,8,9 }; var expected = new List<int> { 1,4,7,2,5,8,3,6,9 }; var result = Method_id_396.LeftRotateMatrix(3, 3, 3, data.ToList(), 1); Assert.Equal(expected, result); }
[Fact] public void TestRotationWithKGreaterThanOne() { var data = new List<int> { 1,2,3,4,5,6 }; var expected = new List<int> { 2,4,6,1,3,5 }; var result = Method_id_396.LeftRotateMatrix(2, 3, 2, data.ToList(), 1); Assert.Equal(expected, result); }
[Fact] public void TestRotationWithKEqualsZeroPerformsOneRotation() { var data = new List<int> { 1,2,3,4 }; var expected = new List<int> { 2,1,4,3 }; var result = Method_id_396.LeftRotateMatrix(2, 2, 0, data.ToList(), 1); Assert.Equal(expected, result); }
[Fact] public void TestEmptyListReturnsEmptyList() { var data = new List<int>(); var expected = new List<int>(); var result = Method_id_396.LeftRotateMatrix(2, 2, 1, data, 1); Assert.Equal(expected, result); }
[Fact] public void TestOneElementMatrixNoEffect() { var data = new List<int> { 42 }; var expected = new List<int> { 42 }; var result = Method_id_396.LeftRotateMatrix(1, 1, 2, data.ToList(), 1); Assert.Equal(expected, result); }
[Fact] public void TestNonSquareMatrixRotation() { var data = new List<int> { 1,2,3,4,5,6 }; var expected = new List<int> { 3,2,1,6,5,4 }; var result = Method_id_396.LeftRotateMatrix(2, 3, 1, data.ToList(), 1); Assert.Equal(expected, result); }
[Fact] public void TestRotationCountGreaterThanPossibleRows() { var data = new List<int> { 1,2,3,4 }; var expected = new List<int> { 1,2,3,4 }; var result = Method_id_396.LeftRotateMatrix(2, 2, 4, data.ToList(), 1); Assert.Equal(expected, result); }

    }
}
