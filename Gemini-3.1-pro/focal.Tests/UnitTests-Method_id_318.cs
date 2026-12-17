using Xunit;

namespace focal.Tests
{
    public class Method_id_318Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPositivePerfectCubeReturnsTrue() { int number = 27; bool result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Fact] public void TestNegativePerfectCubeReturnsTrue() { int number = -64; bool result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Fact] public void TestZeroReturnsTrue() { int number = 0; bool result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Fact] public void TestPositiveNonPerfectCubeReturnsFalse() { int number = 28; bool result = Method_id_318.IsPerfectCube(number); Assert.False(result); }
[Fact] public void TestNegativeNonPerfectCubeReturnsFalse() { int number = -28; bool result = Method_id_318.IsPerfectCube(number); Assert.False(result); }
[Fact] public void TestIntMinValueReturnsFalse() { int number = int.MinValue; bool result = Method_id_318.IsPerfectCube(number); Assert.False(result); }

    }
}
