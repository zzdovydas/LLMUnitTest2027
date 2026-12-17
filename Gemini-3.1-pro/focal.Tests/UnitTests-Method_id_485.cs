using Xunit;

namespace focal.Tests
{
    public class Method_id_485Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestThreeElementsAlignedReturnsTrue() { var obj = new Method_id_485(); var array = new int[] { 1, 2, 3, 4 }; bool result = obj.CheckThreeIndicesAligned(1, array); Assert.True(result); }
[Fact] public void TestThreeElementsNotAlignedFirstGreaterReturnsFalse() { var obj = new Method_id_485(); var array = new int[] { 1, 3, 2, 4 }; bool result = obj.CheckThreeIndicesAligned(1, array); Assert.False(result); }
[Fact] public void TestThreeElementsNotAlignedSecondGreaterReturnsFalse() { var obj = new Method_id_485(); var array = new int[] { 1, 2, 4, 3 }; bool result = obj.CheckThreeIndicesAligned(1, array); Assert.False(result); }
[Fact] public void TestTwoElementsAlignedReturnsTrue() { var obj = new Method_id_485(); var array = new int[] { 1, 2, 3 }; bool result = obj.CheckThreeIndicesAligned(1, array); Assert.True(result); }
[Fact] public void TestTwoElementsNotAlignedReturnsFalse() { var obj = new Method_id_485(); var array = new int[] { 1, 3, 2 }; bool result = obj.CheckThreeIndicesAligned(1, array); Assert.False(result); }
[Fact] public void TestSingleElementReturnsTrue() { var obj = new Method_id_485(); var array = new int[] { 1, 2, 3 }; bool result = obj.CheckThreeIndicesAligned(2, array); Assert.True(result); }
[Fact] public void TestIndexBeyondArrayLengthReturnsTrue() { var obj = new Method_id_485(); var array = new int[] { 1, 2, 3 }; bool result = obj.CheckThreeIndicesAligned(5, array); Assert.True(result); }
[Fact] public void TestEmptyArrayReturnsTrue() { var obj = new Method_id_485(); var array = new int[0]; bool result = obj.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var obj = new Method_id_485(); Assert.Throws<NullReferenceException>(() => obj.CheckThreeIndicesAligned(0, null)); }

    }
}
