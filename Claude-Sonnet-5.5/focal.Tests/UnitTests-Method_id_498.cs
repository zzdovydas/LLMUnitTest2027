using Xunit;

namespace focal.Tests
{
    public class Method_id_498Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[0]); Assert.Equal(0L, result); }
[Fact] public void TestAllUniqueElementsReturnsZero() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 1, 2, 3, 4 }); Assert.Equal(0L, result); }
[Fact] public void TestSingleElementReturnsZero() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 5 }); Assert.Equal(0L, result); }
[Fact] public void TestOneGroupOfTwoReturnsTwo() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 1, 1 }); Assert.Equal(2L, result); }
[Fact] public void TestAllSameElementsReturnsSizeTimesSizeMinusOne() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 7, 7, 7, 7 }); Assert.Equal(12L, result); }
[Fact] public void TestMultipleGroupsWithDuplicatesAndUniques() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 1, 1, 2, 2, 2, 3 }); Assert.Equal(8L, result); }
[Fact] public void TestNullArrayThrowsArgumentNullException() { var instance = new Method_id_498(); Assert.Throws<ArgumentNullException>(() => instance.CountPairsMath(null)); }

    }
}
