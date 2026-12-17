using Xunit;

namespace focal.Tests
{
    public class Method_id_505Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTargetAtMiddleReturnsMiddleIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_505.Search(arr, 5); Assert.Equal(2, result); }
[Fact] public void TestTargetInRightHalfReturnsIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_505.Search(arr, 9); Assert.Equal(4, result); }
[Fact] public void TestTargetInLeftHalfReturnsIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_505.Search(arr, 1); Assert.Equal(0, result); }
[Fact] public void TestTargetNotFoundReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_505.Search(arr, 4); Assert.Equal(-1, result); }
[Fact] public void TestTargetGreaterThanAllReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_505.Search(arr, 100); Assert.Equal(-1, result); }
[Fact] public void TestTargetSmallerThanAllReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_505.Search(arr, -5); Assert.Equal(-1, result); }
[Fact] public void TestEmptyArrayReturnsMinusOne() { int[] arr = new int[0]; int result = Method_id_505.Search(arr, 1); Assert.Equal(-1, result); }
[Fact] public void TestSingleElementFoundReturnsZero() { int[] arr = new int[] { 42 }; int result = Method_id_505.Search(arr, 42); Assert.Equal(0, result); }
[Fact] public void TestSingleElementNotFoundReturnsMinusOne() { int[] arr = new int[] { 42 }; int result = Method_id_505.Search(arr, 7); Assert.Equal(-1, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_505.Search(null, 1)); }

    }
}
