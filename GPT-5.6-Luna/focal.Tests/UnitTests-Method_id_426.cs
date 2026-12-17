using Xunit;

namespace focal.Tests
{
    public class Method_id_426Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestLowGreaterThanHighReturnsMinusOne() { var arr = new[] { 1, 2, 3 }; var result = Method_id_426.BinarySearchRecursiveAux(arr, 2, 2, 1); Assert.Equal(-1, result); }
[Fact] void TestLowEqualsHighReturnsMinusOne() { var arr = new[] { 1, 2, 3 }; var result = Method_id_426.BinarySearchRecursiveAux(arr, 2, 1, 1); Assert.Equal(-1, result); }
[Fact] void TestNumberLessThanMiddleValueReturnsMatchingIndex() { var arr = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_426.BinarySearchRecursiveAux(arr, 1, 0, 4); Assert.Equal(0, result); }
[Fact] void TestNumberGreaterThanMiddleValueReturnsMatchingIndex() { var arr = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_426.BinarySearchRecursiveAux(arr, 9, 0, 4); Assert.Equal(4, result); }
[Fact] void TestNumberEqualToMiddleValueReturnsMiddleIndex() { var arr = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_426.BinarySearchRecursiveAux(arr, 5, 0, 4); Assert.Equal(2, result); }
[Fact] void TestNumberLessThanMiddleValueEventuallyReturnsMinusOne() { var arr = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_426.BinarySearchRecursiveAux(arr, 0, 0, 4); Assert.Equal(-1, result); }
[Fact] void TestNumberGreaterThanMiddleValueEventuallyReturnsMinusOne() { var arr = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_426.BinarySearchRecursiveAux(arr, 10, 0, 4); Assert.Equal(-1, result); }
[Fact] void TestEmptyArrayWithEmptyRangeReturnsMinusOne() { var arr = Array.Empty<int>(); var result = Method_id_426.BinarySearchRecursiveAux(arr, 1, 0, 0); Assert.Equal(-1, result); }

    }
}
