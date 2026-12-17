using Xunit;

namespace focal.Tests
{
    public class Method_id_466Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsMinusOne() { int[] array = new int[0]; int target = 5; int result = Method_id_466.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void TestTargetAtFirstIndexReturnsZero() { int[] array = new int[] { 5, 2, 3 }; int target = 5; int result = Method_id_466.Find(array, target); Assert.Equal(0, result); }
[Fact] public void TestTargetInMiddleReturnsCorrectIndex() { int[] array = new int[] { 1, 2, 3, 4 }; int target = 3; int result = Method_id_466.Find(array, target); Assert.Equal(2, result); }
[Fact] public void TestTargetAtLastIndexReturnsLastIndex() { int[] array = new int[] { 1, 2, 3, 4 }; int target = 4; int result = Method_id_466.Find(array, target); Assert.Equal(3, result); }
[Fact] public void TestTargetNotFoundReturnsMinusOne() { int[] array = new int[] { 1, 2, 3 }; int target = 10; int result = Method_id_466.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void TestDuplicateTargetsReturnsFirstIndex() { int[] array = new int[] { 7, 1, 7, 7 }; int target = 7; int result = Method_id_466.Find(array, target); Assert.Equal(0, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] array = null; Assert.Throws<NullReferenceException>(() => Method_id_466.Find(array, 1)); }

    }
}
