using Xunit;

namespace focal.Tests
{
    public class Method_id_498Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { var instance = new Method_id_498(); int[] input = new int[0]; long result = instance.CountPairsMath(input); Assert.Equal(0, result); }
[Fact] public void TestAllUniqueElementsReturnsZero() { var instance = new Method_id_498(); int[] input = new int[] { 1, 2, 3, 4, 5 }; long result = instance.CountPairsMath(input); Assert.Equal(0, result); }
[Fact] public void TestSingleDuplicateElementReturnsZero() { var instance = new Method_id_498(); int[] input = new int[] { 1 }; long result = instance.CountPairsMath(input); Assert.Equal(0, result); }
[Fact] public void TestAllElementsTheSame() { var instance = new Method_id_498(); int[] input = new int[] { 2, 2, 2, 2 }; long result = instance.CountPairsMath(input); Assert.Equal(12, result); }
[Fact] public void TestSomeDuplicatesDifferentGroups() { var instance = new Method_id_498(); int[] input = new int[] { 1, 1, 2, 3, 3 }; long result = instance.CountPairsMath(input); Assert.Equal(4, result); }
[Fact] public void TestMixedCounts() { var instance = new Method_id_498(); int[] input = new int[] { 4, 4, 4, 2, 3, 3, 1 }; long result = instance.CountPairsMath(input); Assert.Equal(8, result); }

    }
}
