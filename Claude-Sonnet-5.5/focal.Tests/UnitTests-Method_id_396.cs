using Xunit;

namespace focal.Tests
{
    public class Method_id_396Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleRotationReversesEachRow() { var data = new List<int> { 1, 2, 3, 4, 5, 6 }; var result = Method_id_396.LeftRotateMatrix(2, 3, 1, data); Assert.Equal(new List<int> { 3, 2, 1, 6, 5, 4 }, result); }
[Fact] public void TestTwoRotationsReturnOriginalOrder() { var data = new List<int> { 1, 2, 3, 4, 5, 6 }; var result = Method_id_396.LeftRotateMatrix(2, 3, 2, data); Assert.Equal(new List<int> { 1, 2, 3, 4, 5, 6 }, result); }
[Fact] public void TestThreeRotationsRecursesTwice() { var data = new List<int> { 1, 2, 3, 4, 5, 6 }; var result = Method_id_396.LeftRotateMatrix(2, 3, 3, data); Assert.Equal(new List<int> { 3, 2, 1, 6, 5, 4 }, result); }
[Fact] public void TestEmptyDataSingleRotationReturnsEmpty() { var data = new List<int>(); var result = Method_id_396.LeftRotateMatrix(0, 3, 1, data); Assert.Empty(result); }
[Fact] public void TestEmptyDataMultipleRotationsReturnsEmpty() { var data = new List<int>(); var result = Method_id_396.LeftRotateMatrix(0, 3, 3, data); Assert.Empty(result); }
[Fact] public void TestSingleColumnMatrixUnchanged() { var data = new List<int> { 1, 2, 3 }; var result = Method_id_396.LeftRotateMatrix(3, 1, 2, data); Assert.Equal(new List<int> { 1, 2, 3 }, result); }
[Fact] public void TestDataSmallerThanRowSizeThrowsArgumentOutOfRangeException() { var data = new List<int> { 1, 2 }; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_396.LeftRotateMatrix(1, 3, 1, data)); }
[Fact] public void TestExplicitKParameterEqualToKReturnsAfterOneRotation() { var data = new List<int> { 1, 2, 3, 4, 5, 6 }; var result = Method_id_396.LeftRotateMatrix(2, 3, 2, data, 2); Assert.Equal(new List<int> { 3, 2, 1, 6, 5, 4 }, result); }
[Fact] public void TestSingleRowMatrixSingleRotation() { var data = new List<int> { 1, 2, 3, 4 }; var result = Method_id_396.LeftRotateMatrix(1, 4, 1, data); Assert.Equal(new List<int> { 4, 3, 2, 1 }, result); }

    }
}
