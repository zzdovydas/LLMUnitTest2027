using Xunit;

namespace focal.Tests
{
    public class Method_id_465Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsMinusOne() { int[] array = new int[0]; int result = Method_id_465.Find(array, 5); Assert.Equal(-1, result); }
[Fact] public void TestTargetAtMiddleReturnsMiddleIndex() { int[] array = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_465.Find(array, 5); Assert.Equal(2, result); }
[Fact] public void TestTargetInLeftHalfReturnsIndex() { int[] array = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_465.Find(array, 1); Assert.Equal(0, result); }
[Fact] public void TestTargetInRightHalfReturnsIndex() { int[] array = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_465.Find(array, 9); Assert.Equal(4, result); }
[Fact] public void TestTargetNotFoundSmallerThanAllReturnsMinusOne() { int[] array = new int[] { 2, 4, 6, 8 }; int result = Method_id_465.Find(array, 1); Assert.Equal(-1, result); }
[Fact] public void TestTargetNotFoundLargerThanAllReturnsMinusOne() { int[] array = new int[] { 2, 4, 6, 8 }; int result = Method_id_465.Find(array, 10); Assert.Equal(-1, result); }
[Fact] public void TestTargetNotFoundBetweenElementsReturnsMinusOne() { int[] array = new int[] { 2, 4, 6, 8 }; int result = Method_id_465.Find(array, 5); Assert.Equal(-1, result); }
[Fact] public void TestSingleElementArrayTargetFound() { int[] array = new int[] { 42 }; int result = Method_id_465.Find(array, 42); Assert.Equal(0, result); }
[Fact] public void TestSingleElementArrayTargetNotFound() { int[] array = new int[] { 42 }; int result = Method_id_465.Find(array, 7); Assert.Equal(-1, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_465.Find(null, 1)); }

    }
}
