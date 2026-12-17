using Xunit;

namespace focal.Tests
{
    public class Method_id_477Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsUnchanged() { var instance = new Method_id_477(); int[] array = new int[0]; instance.SubtractElements(array, 5); Assert.Empty(array); }
[Fact] public void TestPositiveElementsAreSubtracted() { var instance = new Method_id_477(); int[] array = new int[] { 5, 10, 15 }; instance.SubtractElements(array, 3); Assert.Equal(new int[] { 2, 7, 12 }, array); }
[Fact] public void TestZeroAndNegativeElementsAreNotChanged() { var instance = new Method_id_477(); int[] array = new int[] { 0, -5, -10 }; instance.SubtractElements(array, 3); Assert.Equal(new int[] { 0, -5, -10 }, array); }
[Fact] public void TestMixedElementsOnlyPositiveSubtracted() { var instance = new Method_id_477(); int[] array = new int[] { 4, 0, -2, 7 }; instance.SubtractElements(array, 2); Assert.Equal(new int[] { 2, 0, -2, 5 }, array); }
[Fact] public void TestSubtractGreaterNumberProducesNegative() { var instance = new Method_id_477(); int[] array = new int[] { 1, 2 }; instance.SubtractElements(array, 10); Assert.Equal(new int[] { -9, -8 }, array); }
[Fact] public void TestSubtractZeroLeavesArrayUnchanged() { var instance = new Method_id_477(); int[] array = new int[] { 1, 2, 3 }; instance.SubtractElements(array, 0); Assert.Equal(new int[] { 1, 2, 3 }, array); }
[Fact] public void TestSubtractNegativeNumberAddsToPositiveElements() { var instance = new Method_id_477(); int[] array = new int[] { 1, -1, 0, 3 }; instance.SubtractElements(array, -4); Assert.Equal(new int[] { 5, -1, 0, 7 }, array); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var instance = new Method_id_477(); Assert.Throws<NullReferenceException>(() => instance.SubtractElements(null, 1)); }

    }
}
