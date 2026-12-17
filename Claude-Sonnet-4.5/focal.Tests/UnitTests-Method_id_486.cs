using Xunit;

namespace focal.Tests
{
    public class Method_id_486Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestFirstElementIsSmallest() { var instance = new Method_id_486(); int[] array = new int[] { 1, 5, 10 }; int result = instance.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] internal void TestSecondElementIsSmallest() { var instance = new Method_id_486(); int[] array = new int[] { 5, 1, 10 }; int result = instance.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] internal void TestThirdElementIsSmallest() { var instance = new Method_id_486(); int[] array = new int[] { 5, 10, 1 }; int result = instance.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] internal void TestAllElementsEqual() { var instance = new Method_id_486(); int[] array = new int[] { 3, 3, 3 }; int result = instance.SmallestNumber(0, array); Assert.Equal(3, result); }
[Fact] internal void TestNegativeNumbers() { var instance = new Method_id_486(); int[] array = new int[] { -5, -10, -1 }; int result = instance.SmallestNumber(0, array); Assert.Equal(-10, result); }
[Fact] internal void TestMixedPositiveAndNegative() { var instance = new Method_id_486(); int[] array = new int[] { 5, -3, 10 }; int result = instance.SmallestNumber(0, array); Assert.Equal(-3, result); }
[Fact] internal void TestStartIndexNonZero() { var instance = new Method_id_486(); int[] array = new int[] { 100, 50, 20, 10 }; int result = instance.SmallestNumber(1, array); Assert.Equal(10, result); }
[Fact] internal void TestFirstLessThanSecondButGreaterThanThird() { var instance = new Method_id_486(); int[] array = new int[] { 5, 10, 3 }; int result = instance.SmallestNumber(0, array); Assert.Equal(3, result); }
[Fact] internal void TestSecondLessThanFirstAndThird() { var instance = new Method_id_486(); int[] array = new int[] { 10, 2, 8 }; int result = instance.SmallestNumber(0, array); Assert.Equal(2, result); }
[Fact] internal void TestFirstAndSecondEqualSmallerThanThird() { var instance = new Method_id_486(); int[] array = new int[] { 2, 2, 5 }; int result = instance.SmallestNumber(0, array); Assert.Equal(2, result); }
[Fact] internal void TestFirstAndThirdEqualSmallerThanSecond() { var instance = new Method_id_486(); int[] array = new int[] { 2, 5, 2 }; int result = instance.SmallestNumber(0, array); Assert.Equal(2, result); }
[Fact] internal void TestSecondAndThirdEqualSmallerThanFirst() { var instance = new Method_id_486(); int[] array = new int[] { 5, 2, 2 }; int result = instance.SmallestNumber(0, array); Assert.Equal(2, result); }

    }
}
