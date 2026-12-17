using Xunit;

namespace focal.Tests
{
    public class Method_id_485Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsTrue() { var sut = new Method_id_485(); var array = new int[0]; var result = sut.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] public void TestSingleElementArrayReturnsTrue() { var sut = new Method_id_485(); var array = new int[] { 5 }; var result = sut.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] public void TestTwoElementNonDecreasingArrayReturnsTrue() { var sut = new Method_id_485(); var array = new int[] { 1, 2 }; var result = sut.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] public void TestThreeElementNonDecreasingArrayReturnsTrue() { var sut = new Method_id_485(); var array = new int[] { 1, 2, 3 }; var result = sut.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] public void TestEqualElementsReturnTrue() { var sut = new Method_id_485(); var array = new int[] { 7, 7, 7 }; var result = sut.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] public void TestFirstComparisonDescendingReturnsFalse() { var sut = new Method_id_485(); var array = new int[] { 3, 2, 4 }; var result = sut.CheckThreeIndicesAligned(0, array); Assert.False(result); }
[Fact] public void TestSecondComparisonDescendingReturnsFalse() { var sut = new Method_id_485(); var array = new int[] { 1, 3, 2 }; var result = sut.CheckThreeIndicesAligned(0, array); Assert.False(result); }
[Fact] public void TestNonZeroStartIndexChecksThreeElements() { var sut = new Method_id_485(); var array = new int[] { 9, 1, 2, 3, 0 }; var result = sut.CheckThreeIndicesAligned(1, array); Assert.True(result); }
[Fact] public void TestLastIndexStartReturnsTrue() { var sut = new Method_id_485(); var array = new int[] { 1, 2, 3 }; var result = sut.CheckThreeIndicesAligned(2, array); Assert.True(result); }
[Fact] public void TestStartIndexBeyondArrayReturnsTrue() { var sut = new Method_id_485(); var array = new int[] { 1, 2, 3 }; var result = sut.CheckThreeIndicesAligned(5, array); Assert.True(result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var sut = new Method_id_485(); Assert.Throws<NullReferenceException>(() => sut.CheckThreeIndicesAligned(0, null)); }
[Fact] public void TestNegativeStartIndexThrowsIndexOutOfRangeException() { var sut = new Method_id_485(); var array = new int[] { 1, 2, 3 }; Assert.Throws<IndexOutOfRangeException>(() => sut.CheckThreeIndicesAligned(-1, array)); }

    }
}
