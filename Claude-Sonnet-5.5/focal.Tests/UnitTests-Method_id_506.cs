using Xunit;

namespace focal.Tests
{
    public class Method_id_506Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTargetFoundAtFirstIndexReturnsZero() { int[] arr = new int[] { 5, 3, 1 }; int target = 5; int result = Method_id_506.Search(arr, target); Assert.Equal(0, result); }
[Fact] public void TestTargetFoundInMiddleReturnsIndex() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int target = 3; int result = Method_id_506.Search(arr, target); Assert.Equal(2, result); }
[Fact] public void TestTargetFoundAtLastIndexReturnsLastIndex() { int[] arr = new int[] { 1, 2, 3, 4 }; int target = 4; int result = Method_id_506.Search(arr, target); Assert.Equal(3, result); }
[Fact] public void TestTargetNotFoundReturnsMinusOne() { int[] arr = new int[] { 1, 2, 3 }; int target = 10; int result = Method_id_506.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void TestEmptyArrayReturnsMinusOne() { int[] arr = new int[0]; int target = 1; int result = Method_id_506.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void TestDuplicateTargetReturnsFirstIndex() { int[] arr = new int[] { 7, 2, 7, 7 }; int target = 7; int result = Method_id_506.Search(arr, target); Assert.Equal(0, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; Assert.Throws<NullReferenceException>(() => Method_id_506.Search(arr, 1)); }

    }
}
