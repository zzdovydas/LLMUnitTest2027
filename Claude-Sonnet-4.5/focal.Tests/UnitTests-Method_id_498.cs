using Xunit;

namespace focal.Tests
{
    public class Method_id_498Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsZero() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[0]); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementArrayReturnsZero() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 1 }); Assert.Equal(0, result); }
[Fact] internal void TestAllUniqueElementsReturnsZero() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 1, 2, 3, 4, 5 }); Assert.Equal(0, result); }
[Fact] internal void TestTwoIdenticalElementsReturnsTwo() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 1, 1 }); Assert.Equal(2, result); }
[Fact] internal void TestThreeIdenticalElementsReturnsSix() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 5, 5, 5 }); Assert.Equal(6, result); }
[Fact] internal void TestFourIdenticalElementsReturnsTwelve() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 2, 2, 2, 2 }); Assert.Equal(12, result); }
[Fact] internal void TestMultipleGroupsOfDuplicates() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 1, 1, 2, 2, 2 }); Assert.Equal(8, result); }
[Fact] internal void TestMixedUniqueAndDuplicates() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 1, 2, 3, 3, 3, 4 }); Assert.Equal(6, result); }
[Fact] internal void TestLargeGroupOfDuplicates() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 7, 7, 7, 7, 7 }); Assert.Equal(20, result); }
[Fact] internal void TestNegativeNumbers() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { -1, -1, -1 }); Assert.Equal(6, result); }
[Fact] internal void TestMixedPositiveAndNegativeNumbers() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { -2, -2, 3, 3, 3 }); Assert.Equal(8, result); }
[Fact] internal void TestZeroValues() { var instance = new Method_id_498(); var result = instance.CountPairsMath(new int[] { 0, 0, 0, 0 }); Assert.Equal(12, result); }

    }
}
