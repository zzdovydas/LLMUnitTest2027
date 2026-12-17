using Xunit;

namespace focal.Tests
{
    public class Method_id_466Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsMinusOne() { int[] array = new int[0]; int target = 5; int result = Method_id_466.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void TestTargetFoundReturnsIndex() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int target = 3; int result = Method_id_466.Find(array, target); Assert.Equal(2, result); }
[Fact] public void TestTargetNotFoundReturnsMinusOne() { int[] array = new int[] { 1, 2, 4, 5 }; int target = 3; int result = Method_id_466.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void TestTargetFoundMultipleTimesReturnsFirstIndex() { int[] array = new int[] { 1, 2, 3, 3, 5 }; int target = 3; int result = Method_id_466.Find(array, target); Assert.Equal(2, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] array = null; int target = 5; Assert.Throws<NullReferenceException>(() => Method_id_466.Find(array, target)); }

    }
}
