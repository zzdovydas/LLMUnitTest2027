using Xunit;

namespace focal.Tests
{
    public class Method_id_506Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestTargetFoundAtFirstIndex() { int[] arr = new int[] { 5, 10, 15, 20 }; int target = 5; int result = Method_id_506.Search(arr, target); Assert.Equal(0, result); }
[Fact] internal void TestTargetFoundAtMiddleIndex() { int[] arr = new int[] { 5, 10, 15, 20 }; int target = 15; int result = Method_id_506.Search(arr, target); Assert.Equal(2, result); }
[Fact] internal void TestTargetFoundAtLastIndex() { int[] arr = new int[] { 5, 10, 15, 20 }; int target = 20; int result = Method_id_506.Search(arr, target); Assert.Equal(3, result); }
[Fact] internal void TestTargetNotFoundReturnsNegativeOne() { int[] arr = new int[] { 5, 10, 15, 20 }; int target = 99; int result = Method_id_506.Search(arr, target); Assert.Equal(-1, result); }
[Fact] internal void TestEmptyArrayReturnsNegativeOne() { int[] arr = new int[] { }; int target = 5; int result = Method_id_506.Search(arr, target); Assert.Equal(-1, result); }
[Fact] internal void TestSingleElementArrayTargetFound() { int[] arr = new int[] { 42 }; int target = 42; int result = Method_id_506.Search(arr, target); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementArrayTargetNotFound() { int[] arr = new int[] { 42 }; int target = 10; int result = Method_id_506.Search(arr, target); Assert.Equal(-1, result); }
[Fact] internal void TestArrayWithDuplicatesReturnsFirstOccurrence() { int[] arr = new int[] { 1, 2, 3, 2, 5 }; int target = 2; int result = Method_id_506.Search(arr, target); Assert.Equal(1, result); }
[Fact] internal void TestArrayWithNegativeNumbers() { int[] arr = new int[] { -5, -10, 0, 10, 5 }; int target = -10; int result = Method_id_506.Search(arr, target); Assert.Equal(1, result); }
[Fact] internal void TestArrayWithZero() { int[] arr = new int[] { 1, 0, -1 }; int target = 0; int result = Method_id_506.Search(arr, target); Assert.Equal(1, result); }

    }
}
