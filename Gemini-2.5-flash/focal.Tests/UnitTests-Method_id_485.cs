using Xunit;

namespace focal.Tests
{
    public class Method_id_485Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { Method_id_485 instance = new Method_id_485(); int startIndex = 0; int[] array = null; Assert.Throws<NullReferenceException>(() => instance.CheckThreeIndicesAligned(startIndex, array)); }
[Fact] public void TestEmptyArrayReturnsTrue() { Method_id_485 instance = new Method_id_485(); int startIndex = 0; int[] array = new int[0]; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.True(result); }
[Fact] public void TestSingleElementArrayReturnsTrue() { Method_id_485 instance = new Method_id_485(); int startIndex = 0; int[] array = new int[] { 1 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.True(result); }
[Fact] public void TestTwoElementsArrayIncreasingReturnsTrue() { Method_id_485 instance = new Method_id_485(); int startIndex = 0; int[] array = new int[] { 1, 2 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.True(result); }
[Fact] public void TestTwoElementsArrayDecreasingReturnsFalse() { Method_id_485 instance = new Method_id_485(); int startIndex = 0; int[] array = new int[] { 2, 1 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.False(result); }
[Fact] public void TestThreeElementsArrayIncreasingReturnsTrue() { Method_id_485 instance = new Method_id_485(); int startIndex = 0; int[] array = new int[] { 1, 2, 3 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.True(result); }
[Fact] public void TestThreeElementsArrayWithFirstPairDecreasingReturnsFalse() { Method_id_485 instance = new Method_id_485(); int startIndex = 0; int[] array = new int[] { 3, 2, 1 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.False(result); }
[Fact] public void TestThreeElementsArrayWithSecondPairDecreasingReturnsFalse() { Method_id_485 instance = new Method_id_485(); int startIndex = 0; int[] array = new int[] { 1, 3, 2 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.False(result); }
[Fact] public void TestThreeElementsArrayWithEqualValuesReturnsTrue() { Method_id_485 instance = new Method_id_485(); int startIndex = 0; int[] array = new int[] { 1, 1, 1 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.True(result); }
[Fact] public void TestLargerArrayWithIncreasingSubsequenceReturnsTrue() { Method_id_485 instance = new Method_id_485(); int startIndex = 1; int[] array = new int[] { 0, 5, 10, 15, 20 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.True(result); }
[Fact] public void TestLargerArrayWithDecreasingSubsequenceAtStartReturnsFalse() { Method_id_485 instance = new Method_id_485(); int startIndex = 0; int[] array = new int[] { 5, 2, 3, 4, 5 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.False(result); }
[Fact] public void TestLargerArrayWithDecreasingSubsequenceInMiddleReturnsFalse() { Method_id_485 instance = new Method_id_485(); int startIndex = 1; int[] array = new int[] { 1, 5, 4, 10, 12 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.False(result); }
[Fact] public void TestStartIndexAtEndOfArrayReturnsTrue() { Method_id_485 instance = new Method_id_485(); int startIndex = 4; int[] array = new int[] { 1, 2, 3, 4, 5 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.True(result); }
[Fact] public void TestStartIndexJustBeforeEndOfArrayReturnsTrueIfIncreasing() { Method_id_485 instance = new Method_id_485(); int startIndex = 3; int[] array = new int[] { 1, 2, 3, 4, 5 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.True(result); }
[Fact] public void TestStartIndexJustBeforeEndOfArrayReturnsFalseIfDecreasing() { Method_id_485 instance = new Method_id_485(); int startIndex = 3; int[] array = new int[] { 1, 2, 3, 5, 4 }; bool result = instance.CheckThreeIndicesAligned(startIndex, array); Assert.False(result); }
[Fact] public void TestNegativeStartIndexThrowsIndexOutOfRangeException() { Method_id_485 instance = new Method_id_485(); int startIndex = -1; int[] array = new int[] { 1, 2, 3, 4, 5 }; Assert.Throws<IndexOutOfRangeException>(() => instance.CheckThreeIndicesAligned(startIndex, array)); }

    }
}
