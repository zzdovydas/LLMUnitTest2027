using Xunit;

namespace focal.Tests
{
    public class Method_id_355Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { Method_id_355 instance = new Method_id_355(); Assert.Throws<NullReferenceException>(() => instance.FindNextGreaterElement(null)); }
[Fact] public void TestEmptyArrayReturnsEmptyArray() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[0]; int[] expected = new int[0]; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(expected, result); }
[Fact] public void TestIncreasingSequenceReturnsNextElements() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 1, 2, 3 }; int[] expected = new int[] { 2, 3, -1 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(expected, result); }
[Fact] public void TestDecreasingSequenceReturnsNegativeOnes() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 3, 2, 1 }; int[] expected = new int[] { -1, -1, -1 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(expected, result); }
[Fact] public void TestMixedSequenceReturnsCorrectNextGreaterElements() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 4, 1, 2, 5 }; int[] expected = new int[] { 5, 2, 5, -1 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(expected, result); }
[Fact] public void TestDuplicateElementsReturnsNegativeOnes() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 2, 2, 2 }; int[] expected = new int[] { -1, -1, -1 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(expected, result); }

    }
}
