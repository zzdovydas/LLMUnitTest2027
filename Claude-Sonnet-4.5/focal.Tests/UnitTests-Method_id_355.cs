using Xunit;

namespace focal.Tests
{
    public class Method_id_355Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNullInputThrowsArgumentNullException() { var instance = new Method_id_355(); Assert.Throws<NullReferenceException>(() => instance.FindNextGreaterElement(null)); }
[Fact] internal void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_355(); int[] nums = new int[0]; int[] result = instance.FindNextGreaterElement(nums); Assert.Empty(result); }
[Fact] internal void TestSingleElementReturnsMinusOne() { var instance = new Method_id_355(); int[] nums = new int[] { 5 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { -1 }, result); }
[Fact] internal void TestTwoElementsAscendingOrder() { var instance = new Method_id_355(); int[] nums = new int[] { 3, 5 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { 5, -1 }, result); }
[Fact] internal void TestTwoElementsDescendingOrder() { var instance = new Method_id_355(); int[] nums = new int[] { 5, 3 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { -1, -1 }, result); }
[Fact] internal void TestAllElementsInAscendingOrder() { var instance = new Method_id_355(); int[] nums = new int[] { 1, 2, 3, 4, 5 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { 2, 3, 4, 5, -1 }, result); }
[Fact] internal void TestAllElementsInDescendingOrder() { var instance = new Method_id_355(); int[] nums = new int[] { 5, 4, 3, 2, 1 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { -1, -1, -1, -1, -1 }, result); }
[Fact] internal void TestMixedElementsWithNextGreater() { var instance = new Method_id_355(); int[] nums = new int[] { 4, 5, 2, 10, 8 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { 5, 10, 10, -1, -1 }, result); }
[Fact] internal void TestAllElementsEqual() { var instance = new Method_id_355(); int[] nums = new int[] { 3, 3, 3, 3 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { -1, -1, -1, -1 }, result); }
[Fact] internal void TestWithNegativeNumbers() { var instance = new Method_id_355(); int[] nums = new int[] { -5, -3, -8, -1, -10 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { -3, -1, -1, -1, -1 }, result); }
[Fact] internal void TestWithMixedPositiveAndNegativeNumbers() { var instance = new Method_id_355(); int[] nums = new int[] { -2, 5, -1, 3, 1 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { 5, -1, 3, -1, -1 }, result); }
[Fact] internal void TestComplexScenarioWithMultiplePops() { var instance = new Method_id_355(); int[] nums = new int[] { 2, 1, 2, 4, 3 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { 4, 2, 4, -1, -1 }, result); }
[Fact] internal void TestLargeArrayWithPattern() { var instance = new Method_id_355(); int[] nums = new int[] { 1, 3, 2, 4, 5, 3, 2, 1 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { 3, 4, 4, 5, -1, -1, -1, -1 }, result); }
[Fact] internal void TestStackEmptyConditionWithSingleGreater() { var instance = new Method_id_355(); int[] nums = new int[] { 1, 10, 2 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { 10, -1, -1 }, result); }
[Fact] internal void TestZeroElements() { var instance = new Method_id_355(); int[] nums = new int[] { 0, 0, 0 }; int[] result = instance.FindNextGreaterElement(nums); Assert.Equal(new int[] { -1, -1, -1 }, result); }

    }
}
