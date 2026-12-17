using Xunit;

namespace focal.Tests
{
    public class Method_id_473Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestArrayWithAllZeroesReturnsFalse() { var instance = new Method_id_473(); int[] input = {0, 0, 0}; bool result = instance.ContainsALadders(input); Assert.False(result); }
[Fact] public void TestArrayWithAtLeastOneNonZeroReturnsTrue() { var instance = new Method_id_473(); int[] input = {0, 2, 0}; bool result = instance.ContainsALadders(input); Assert.True(result); }
[Fact] public void TestArrayWithAllNonZeroReturnsTrue() { var instance = new Method_id_473(); int[] input = {1, 2, 3}; bool result = instance.ContainsALadders(input); Assert.True(result); }
[Fact] public void TestEmptyArrayReturnsFalse() { var instance = new Method_id_473(); int[] input = new int[0]; bool result = instance.ContainsALadders(input); Assert.False(result); }

    }
}
