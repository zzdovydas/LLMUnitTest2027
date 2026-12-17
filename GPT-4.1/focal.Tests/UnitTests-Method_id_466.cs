using Xunit;

namespace focal.Tests
{
    public class Method_id_466Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsMinusOne() { int[] array = new int[0]; int target = 5; int result = Method_id_466.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void TestTargetFoundAtBeginning() { int[] array = new int[] { 10, 2, 3 }; int target = 10; int result = Method_id_466.Find(array, target); Assert.Equal(0, result); }
[Fact] public void TestTargetFoundAtEnd() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int target = 5; int result = Method_id_466.Find(array, target); Assert.Equal(4, result); }
[Fact] public void TestTargetNotFoundReturnsMinusOne() { int[] array = new int[] { 7, 8, 10 }; int target = 2; int result = Method_id_466.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void TestTargetFoundInMiddle() { int[] array = new int[] { 100, 200, 300, 400 }; int target = 300; int result = Method_id_466.Find(array, target); Assert.Equal(2, result); }
[Fact] public void TestMultipleOccurrencesReturnsFirstIndex() { int[] array = new int[] { 5, 2, 5, 3, 5 }; int target = 5; int result = Method_id_466.Find(array, target); Assert.Equal(0, result); }

    }
}
