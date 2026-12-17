using Xunit;

namespace focal.Tests
{
    public class Method_id_485Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortedWindowReturnsTrue() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(0, new int[] { 1, 2, 3, 4, 5 }); Assert.True(result); }
[Fact] public void TestFirstPairDescendingReturnsFalse() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(0, new int[] { 3, 2, 1 }); Assert.False(result); }
[Fact] public void TestSecondPairDescendingReturnsFalse() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(0, new int[] { 1, 2, 1, 5 }); Assert.False(result); }
[Fact] public void TestStartNearEndNoIterationsReturnsTrue() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(2, new int[] { 1, 2, 3 }); Assert.True(result); }
[Fact] public void TestTwoElementArraySortedReturnsTrue() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(0, new int[] { 1, 2 }); Assert.True(result); }
[Fact] public void TestTwoElementArrayDescendingReturnsFalse() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(0, new int[] { 2, 1 }); Assert.False(result); }
[Fact] public void TestEmptyArrayReturnsTrue() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(0, new int[0]); Assert.True(result); }
[Fact] public void TestDescentOutsideWindowIsIgnored() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(0, new int[] { 1, 2, 3, 0 }); Assert.True(result); }
[Fact] public void TestStartBeyondLengthReturnsTrue() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(5, new int[] { 3, 2, 1 }); Assert.True(result); }
[Fact] public void TestEqualElementsReturnsTrue() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(0, new int[] { 2, 2, 2 }); Assert.True(result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var obj = new Method_id_485(); Assert.Throws<NullReferenceException>(() => obj.CheckThreeIndicesAligned(0, null)); }
[Fact] public void TestNonZeroStartDescendingReturnsFalse() { var obj = new Method_id_485(); var result = obj.CheckThreeIndicesAligned(1, new int[] { 1, 5, 3, 4 }); Assert.False(result); }

    }
}
