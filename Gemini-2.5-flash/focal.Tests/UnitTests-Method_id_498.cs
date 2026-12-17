using Xunit;

namespace focal.Tests
{
    public class Method_id_498Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CountPairsMathNullArrayThrowsArgumentNullException() { Method_id_498 instance = new Method_id_498(); int[] array = null; Assert.Throws<ArgumentNullException>(() => instance.CountPairsMath(array)); }
[Fact] public void CountPairsMathEmptyArrayReturnsZero() { Method_id_498 instance = new Method_id_498(); int[] array = new int[0]; long result = instance.CountPairsMath(array); Assert.Equal(0, result); }
[Fact] public void CountPairsMathAllUniqueElementsReturnsZero() { Method_id_498 instance = new Method_id_498(); int[] array = { 1, 2, 3, 4, 5 }; long result = instance.CountPairsMath(array); Assert.Equal(0, result); }
[Fact] public void CountPairsMathSingleElementReturnsZero() { Method_id_498 instance = new Method_id_498(); int[] array = { 42 }; long result = instance.CountPairsMath(array); Assert.Equal(0, result); }
[Fact] public void CountPairsMathTwoIdenticalElementsReturnsTwo() { Method_id_498 instance = new Method_id_498(); int[] array = { 7, 7 }; long result = instance.CountPairsMath(array); Assert.Equal(2, result); }
[Fact] public void CountPairsMathThreeIdenticalElementsReturnsSix() { Method_id_498 instance = new Method_id_498(); int[] array = { 10, 10, 10 }; long result = instance.CountPairsMath(array); Assert.Equal(6, result); }
[Fact] public void CountPairsMathMultipleGroupsReturnsCorrectSum() { Method_id_498 instance = new Method_id_498(); int[] array = { 1, 1, 2, 2, 3, 3, 3 }; long result = instance.CountPairsMath(array); Assert.Equal(10, result); }
[Fact] public void CountPairsMathMixedElementsReturnsCorrectCount() { Method_id_498 instance = new Method_id_498(); int[] array = { 1, 2, 2, 3, 4, 4, 4, 5 }; long result = instance.CountPairsMath(array); Assert.Equal(8, result); }
[Fact] public void CountPairsMathLargeNumberOfDuplicatesReturnsLongValue() { Method_id_498 instance = new Method_id_498(); int largeCount = 50000; int[] array = System.Linq.Enumerable.Repeat(1, largeCount).ToArray(); long expected = (long)largeCount * (largeCount - 1); long result = instance.CountPairsMath(array); Assert.Equal(expected, result); }
[Fact] public void CountPairsMathNegativeNumbersHandledCorrectly() { Method_id_498 instance = new Method_id_498(); int[] array = { -1, -1, -2, -2, -2 }; long result = instance.CountPairsMath(array); Assert.Equal(8, result); }
[Fact] public void CountPairsMathZeroHandledCorrectly() { Method_id_498 instance = new Method_id_498(); int[] array = { 0, 0, 0, 1, 2 }; long result = instance.CountPairsMath(array); Assert.Equal(6, result); }

    }
}
