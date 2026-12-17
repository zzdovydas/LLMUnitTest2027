using Xunit;

namespace focal.Tests
{
    public class Method_id_466Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsMinusOne() { int[] array = new int[0]; int result = Method_id_466.Find(array, 5); Assert.Equal(-1, result); }
[Fact] internal void TestTargetFoundAtFirstIndex() { int[] array = new int[] { 10, 20, 30, 40 }; int result = Method_id_466.Find(array, 10); Assert.Equal(0, result); }
[Fact] internal void TestTargetFoundAtMiddleIndex() { int[] array = new int[] { 10, 20, 30, 40 }; int result = Method_id_466.Find(array, 30); Assert.Equal(2, result); }
[Fact] internal void TestTargetFoundAtLastIndex() { int[] array = new int[] { 10, 20, 30, 40 }; int result = Method_id_466.Find(array, 40); Assert.Equal(3, result); }
[Fact] internal void TestTargetNotFoundReturnsMinusOne() { int[] array = new int[] { 10, 20, 30, 40 }; int result = Method_id_466.Find(array, 50); Assert.Equal(-1, result); }
[Fact] internal void TestSingleElementArrayTargetFound() { int[] array = new int[] { 100 }; int result = Method_id_466.Find(array, 100); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementArrayTargetNotFound() { int[] array = new int[] { 100 }; int result = Method_id_466.Find(array, 200); Assert.Equal(-1, result); }
[Fact] internal void TestArrayWithDuplicatesReturnsFirstOccurrence() { int[] array = new int[] { 5, 10, 5, 20, 5 }; int result = Method_id_466.Find(array, 5); Assert.Equal(0, result); }
[Fact] internal void TestArrayWithNegativeNumbers() { int[] array = new int[] { -10, -20, -30, -40 }; int result = Method_id_466.Find(array, -30); Assert.Equal(2, result); }
[Fact] internal void TestArrayWithZero() { int[] array = new int[] { 0, 1, 2, 3 }; int result = Method_id_466.Find(array, 0); Assert.Equal(0, result); }

    }
}
