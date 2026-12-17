using Xunit;

namespace focal.Tests
{
    public class Method_id_465Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsMinusOne() { int[] array = new int[0]; int target = 5; int result = Method_id_465.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void TestTargetFoundInMiddleReturnsIndex() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int target = 3; int result = Method_id_465.Find(array, target); Assert.Equal(2, result); }
[Fact] public void TestTargetFoundAtStartReturnsIndex() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int target = 1; int result = Method_id_465.Find(array, target); Assert.Equal(0, result); }
[Fact] public void TestTargetFoundAtEndReturnsIndex() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int target = 5; int result = Method_id_465.Find(array, target); Assert.Equal(4, result); }
[Fact] public void TestTargetSmallerThanAllElementsReturnsMinusOne() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int target = 0; int result = Method_id_465.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void TestTargetGreaterThanAllElementsReturnsMinusOne() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int target = 6; int result = Method_id_465.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void TestTargetNotPresentButInArrayRangeReturnsMinusOne() { int[] array = new int[] { 1, 3, 5 }; int target = 4; int result = Method_id_465.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] array = null; int target = 5; Assert.Throws<System.NullReferenceException>(() => Method_id_465.Find(array, target)); }

    }
}
