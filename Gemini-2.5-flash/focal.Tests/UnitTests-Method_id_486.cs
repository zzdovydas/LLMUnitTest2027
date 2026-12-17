using Xunit;

namespace focal.Tests
{
    public class Method_id_486Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFirstElementIsSmallest() { Method_id_486 instance = new Method_id_486(); int[] array = {1, 5, 3}; int startIndex = 0; int expected = 1; int actual = instance.SmallestNumber(startIndex, array); Assert.Equal(expected, actual); }
[Fact] public void TestSecondElementIsSmallest() { Method_id_486 instance = new Method_id_486(); int[] array = {5, 1, 3}; int startIndex = 0; int expected = 1; int actual = instance.SmallestNumber(startIndex, array); Assert.Equal(expected, actual); }
[Fact] public void TestThirdElementIsSmallestWhenFirstIsComparedFirst() { Method_id_486 instance = new Method_id_486(); int[] array = {5, 10, 1}; int startIndex = 0; int expected = 1; int actual = instance.SmallestNumber(startIndex, array); Assert.Equal(expected, actual); }
[Fact] public void TestThirdElementIsSmallestWhenSecondIsComparedFirst() { Method_id_486 instance = new Method_id_486(); int[] array = {5, 3, 1}; int startIndex = 0; int expected = 1; int actual = instance.SmallestNumber(startIndex, array); Assert.Equal(expected, actual); }
[Fact] public void TestAllElementsAreEqual() { Method_id_486 instance = new Method_id_486(); int[] array = {7, 7, 7}; int startIndex = 0; int expected = 7; int actual = instance.SmallestNumber(startIndex, array); Assert.Equal(expected, actual); }
[Fact] public void TestWithNegativeNumbersSmallestAtFirstIndex() { Method_id_486 instance = new Method_id_486(); int[] array = {-10, -5, -8}; int startIndex = 0; int expected = -10; int actual = instance.SmallestNumber(startIndex, array); Assert.Equal(expected, actual); }
[Fact] public void TestWithMixedNumbersSmallestIsZero() { Method_id_486 instance = new Method_id_486(); int[] array = {5, 0, 3}; int startIndex = 0; int expected = 0; int actual = instance.SmallestNumber(startIndex, array); Assert.Equal(expected, actual); }
[Fact] public void TestWithMixedNumbersSmallestIsNegative() { Method_id_486 instance = new Method_id_486(); int[] array = {5, 1, -3}; int startIndex = 0; int expected = -3; int actual = instance.SmallestNumber(startIndex, array); Assert.Equal(expected, actual); }
[Fact] public void TestWithNonZeroStartIndex() { Method_id_486 instance = new Method_id_486(); int[] array = {10, 20, 1, 5, 3}; int startIndex = 2; int expected = 1; int actual = instance.SmallestNumber(startIndex, array); Assert.Equal(expected, actual); }

    }
}
