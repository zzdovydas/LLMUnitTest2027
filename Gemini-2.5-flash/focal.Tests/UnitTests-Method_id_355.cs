using Xunit;

namespace focal.Tests
{
    public class Method_id_355Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindNextGreaterElementThrowsNullReferenceExceptionForNullInput() { Method_id_355 instance = new Method_id_355(); int[] nums = null; Assert.Throws<NullReferenceException>(() => instance.FindNextGreaterElement(nums)); }
[Fact] public void FindNextGreaterElementReturnsEmptyArrayForEmptyInput() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[0]; int[] expected = new int[0]; int[] actual = instance.FindNextGreaterElement(nums); Assert.Equal(expected, actual); }
[Fact] public void FindNextGreaterElementReturnsNegativeOneForSingleElementArray() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 5 }; int[] expected = new int[] { -1 }; int[] actual = instance.FindNextGreaterElement(nums); Assert.Equal(expected, actual); }
[Fact] public void FindNextGreaterElementHandlesDecreasingSequence() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { -1, -1, -1, -1, -1 }; int[] actual = instance.FindNextGreaterElement(nums); Assert.Equal(expected, actual); }
[Fact] public void FindNextGreaterElementHandlesIncreasingSequence() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 2, 3, 4, 5, -1 }; int[] actual = instance.FindNextGreaterElement(nums); Assert.Equal(expected, actual); }
[Fact] public void FindNextGreaterElementHandlesMixedSequence() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 4, 5, 2, 25 }; int[] expected = new int[] { 5, 25, 25, -1 }; int[] actual = instance.FindNextGreaterElement(nums); Assert.Equal(expected, actual); }
[Fact] public void FindNextGreaterElementHandlesDuplicateElements() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 1, 2, 1, 3 }; int[] expected = new int[] { 2, 3, 3, -1 }; int[] actual = instance.FindNextGreaterElement(nums); Assert.Equal(expected, actual); }
[Fact] public void FindNextGreaterElementHandlesLargestElementAtBeginning() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 10, 3, 5, 2 }; int[] expected = new int[] { -1, 5, -1, -1 }; int[] actual = instance.FindNextGreaterElement(nums); Assert.Equal(expected, actual); }
[Fact] public void FindNextGreaterElementHandlesComplexScenario() { Method_id_355 instance = new Method_id_355(); int[] nums = new int[] { 1, 5, 2, 6, 3 }; int[] expected = new int[] { 5, 6, 6, -1, -1 }; int[] actual = instance.FindNextGreaterElement(nums); Assert.Equal(expected, actual); }

    }
}
