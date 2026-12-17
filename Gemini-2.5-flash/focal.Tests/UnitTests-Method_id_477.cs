using Xunit;

namespace focal.Tests
{
    public class Method_id_477Tests
    {
        // Generated tests will be inserted below.
[Fact] public void SubtractElementsEmptyArrayDoesNotModifyArray() { Method_id_477 instance = new Method_id_477(); int[] array = new int[0]; int[] expectedArray = new int[0]; instance.SubtractElements(array, 10); Assert.Equal(expectedArray, array); }
[Fact] public void SubtractElementsPositiveNumbersSubtractsCorrectly() { Method_id_477 instance = new Method_id_477(); int[] array = {5, 10, 15}; int numberToSubtract = 3; int[] expectedArray = {2, 7, 12}; instance.SubtractElements(array, numberToSubtract); Assert.Equal(expectedArray, array); }
[Fact] public void SubtractElementsMixedNumbersSubtractsOnlyPositive() { Method_id_477 instance = new Method_id_477(); int[] array = {7, -2, 0, 12, -5}; int numberToSubtract = 4; int[] expectedArray = {3, -2, 0, 8, -5}; instance.SubtractElements(array, numberToSubtract); Assert.Equal(expectedArray, array); }
[Fact] public void SubtractElementsAllNegativeOrZeroDoesNotModifyArray() { Method_id_477 instance = new Method_id_477(); int[] array = {-1, -5, 0, -10}; int numberToSubtract = 5; int[] expectedArray = {-1, -5, 0, -10}; instance.SubtractElements(array, numberToSubtract); Assert.Equal(expectedArray, array); }
[Fact] public void SubtractElementsWithNegativeNumberAddsToPositiveElements() { Method_id_477 instance = new Method_id_477(); int[] array = {8, 3, -2}; int numberToSubtract = -5; int[] expectedArray = {13, 8, -2}; instance.SubtractElements(array, numberToSubtract); Assert.Equal(expectedArray, array); }
[Fact] public void SubtractElementsWithZeroNumberDoesNotModifyPositiveElements() { Method_id_477 instance = new Method_id_477(); int[] array = {10, -5, 0, 1}; int numberToSubtract = 0; int[] expectedArray = {10, -5, 0, 1}; instance.SubtractElements(array, numberToSubtract); Assert.Equal(expectedArray, array); }
[Fact] public void SubtractElementsResultingInZero() { Method_id_477 instance = new Method_id_477(); int[] array = {7}; int numberToSubtract = 7; int[] expectedArray = {0}; instance.SubtractElements(array, numberToSubtract); Assert.Equal(expectedArray, array); }
[Fact] public void SubtractElementsResultingInNegative() { Method_id_477 instance = new Method_id_477(); int[] array = {5}; int numberToSubtract = 10; int[] expectedArray = {-5}; instance.SubtractElements(array, numberToSubtract); Assert.Equal(expectedArray, array); }

    }
}
