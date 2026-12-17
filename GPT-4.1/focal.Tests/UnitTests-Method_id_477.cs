using Xunit;

namespace focal.Tests
{
    public class Method_id_477Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SubtractElements_ArrayWithAllPositiveNumbers_SubtractsNumberFromAllElements() { var instance = new Method_id_477(); int[] array = { 5, 10, 3 }; int[] expected = { 3, 8, 1 }; int number = 2; instance.SubtractElements(array, number); Assert.Equal(expected, array); }
[Fact] public void SubtractElements_ArrayWithAllNonPositiveNumbers_NoChangesToArray() { var instance = new Method_id_477(); int[] array = { 0, -1, -5 }; int[] expected = { 0, -1, -5 }; int number = 4; instance.SubtractElements(array, number); Assert.Equal(expected, array); }
[Fact] public void SubtractElements_ArrayWithMixedPositiveAndNonPositiveNumbers_OnlyPositiveElementsAreSubtracted() { var instance = new Method_id_477(); int[] array = { 0, 3, -2, 6 }; int[] expected = { 0, 1, -2, 4 }; int number = 2; instance.SubtractElements(array, number); Assert.Equal(expected, array); }
[Fact] public void SubtractElements_EmptyArray_NoExceptionAndArrayRemainsEmpty() { var instance = new Method_id_477(); int[] array = new int[0]; int number = 7; instance.SubtractElements(array, number); Assert.Empty(array); }
[Fact] public void SubtractElements_ArrayWithSinglePositiveNumber_SubtractsNumber() { var instance = new Method_id_477(); int[] array = { 9 }; int[] expected = { 4 }; int number = 5; instance.SubtractElements(array, number); Assert.Equal(expected, array); }
[Fact] public void SubtractElements_ArrayWithSingleZero_NoChange() { var instance = new Method_id_477(); int[] array = { 0 }; int[] expected = { 0 }; int number = 15; instance.SubtractElements(array, number); Assert.Equal(expected, array); }
[Fact] public void SubtractElements_ArrayWithSingleNegativeNumber_NoChange() { var instance = new Method_id_477(); int[] array = { -4 }; int[] expected = { -4 }; int number = 3; instance.SubtractElements(array, number); Assert.Equal(expected, array); }

    }
}
