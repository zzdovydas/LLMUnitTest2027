using Xunit;

namespace focal.Tests
{
    public class Method_id_505Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSearchEmptyArrayReturnsNegativeOne() { int[] arr = new int[0]; int target = 5; int result = Method_id_505.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void TestSearchSingleElementFoundReturnsZero() { int[] arr = new int[] { 5 }; int target = 5; int result = Method_id_505.Search(arr, target); Assert.Equal(0, result); }
[Fact] public void TestSearchSingleElementNotFoundReturnsNegativeOne() { int[] arr = new int[] { 5 }; int target = 3; int result = Method_id_505.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void TestSearchTargetAtMiddleReturnsIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int target = 5; int result = Method_id_505.Search(arr, target); Assert.Equal(2, result); }
[Fact] public void TestSearchTargetInLeftHalfReturnsIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int target = 3; int result = Method_id_505.Search(arr, target); Assert.Equal(1, result); }
[Fact] public void TestSearchTargetInRightHalfReturnsIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int target = 7; int result = Method_id_505.Search(arr, target); Assert.Equal(3, result); }
[Fact] public void TestSearchTargetNotFoundGreaterReturnsNegativeOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int target = 10; int result = Method_id_505.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void TestSearchTargetNotFoundLessReturnsNegativeOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int target = 0; int result = Method_id_505.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void TestSearchTargetNotFoundBetweenReturnsNegativeOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int target = 4; int result = Method_id_505.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void TestSearchNullArrayThrowsNullReferenceException() { int[] arr = null; int target = 5; Assert.Throws<System.NullReferenceException>(() => Method_id_505.Search(arr, target)); }

    }
}
