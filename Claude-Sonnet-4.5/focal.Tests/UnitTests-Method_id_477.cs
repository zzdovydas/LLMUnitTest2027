using Xunit;

namespace focal.Tests
{
    public class Method_id_477Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSubtractElementsWithAllPositiveNumbers() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { 5, 10, 15, 20 }; int number = 3; instance.SubtractElements(array, number); Assert.Equal(2, array[0]); Assert.Equal(7, array[1]); Assert.Equal(12, array[2]); Assert.Equal(17, array[3]); }
[Fact] internal void TestSubtractElementsWithAllNegativeNumbers() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { -5, -10, -15, -20 }; int number = 3; instance.SubtractElements(array, number); Assert.Equal(-5, array[0]); Assert.Equal(-10, array[1]); Assert.Equal(-15, array[2]); Assert.Equal(-20, array[3]); }
[Fact] internal void TestSubtractElementsWithMixedNumbers() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { 10, -5, 0, 15, -3 }; int number = 4; instance.SubtractElements(array, number); Assert.Equal(6, array[0]); Assert.Equal(-5, array[1]); Assert.Equal(0, array[2]); Assert.Equal(11, array[3]); Assert.Equal(-3, array[4]); }
[Fact] internal void TestSubtractElementsWithZeroElements() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { 0, 0, 0 }; int number = 5; instance.SubtractElements(array, number); Assert.Equal(0, array[0]); Assert.Equal(0, array[1]); Assert.Equal(0, array[2]); }
[Fact] internal void TestSubtractElementsWithEmptyArray() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { }; int number = 5; instance.SubtractElements(array, number); Assert.Empty(array); }
[Fact] internal void TestSubtractElementsWithSinglePositiveElement() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { 100 }; int number = 25; instance.SubtractElements(array, number); Assert.Equal(75, array[0]); }
[Fact] internal void TestSubtractElementsWithSingleNegativeElement() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { -50 }; int number = 10; instance.SubtractElements(array, number); Assert.Equal(-50, array[0]); }
[Fact] internal void TestSubtractElementsResultingInNegative() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { 5, 3, 8 }; int number = 10; instance.SubtractElements(array, number); Assert.Equal(-5, array[0]); Assert.Equal(-7, array[1]); Assert.Equal(-2, array[2]); }
[Fact] internal void TestSubtractElementsWithZeroSubtraction() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { 5, 10, 15 }; int number = 0; instance.SubtractElements(array, number); Assert.Equal(5, array[0]); Assert.Equal(10, array[1]); Assert.Equal(15, array[2]); }
[Fact] internal void TestSubtractElementsWithNegativeSubtraction() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { 5, 10, 15 }; int number = -5; instance.SubtractElements(array, number); Assert.Equal(10, array[0]); Assert.Equal(15, array[1]); Assert.Equal(20, array[2]); }
[Fact] internal void TestSubtractElementsWithOnlyOnePositiveElement() { Method_id_477 instance = new Method_id_477(); int[] array = new int[] { 1 }; int number = 1; instance.SubtractElements(array, number); Assert.Equal(0, array[0]); }

    }
}
