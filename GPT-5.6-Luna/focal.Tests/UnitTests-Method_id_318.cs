using Xunit;

namespace focal.Tests
{
    public class Method_id_318Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestPositivePerfectCubeReturnsTrue() { var number = 27; var result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Fact] void TestZeroReturnsTrue() { var number = 0; var result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Fact] void TestPositiveNonPerfectCubeReturnsFalse() { var number = 2; var result = Method_id_318.IsPerfectCube(number); Assert.False(result); }
[Fact] void TestNegativePerfectCubeReturnsTrue() { var number = -27; var result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Fact] void TestNegativeNonPerfectCubeReturnsFalse() { var number = -2; var result = Method_id_318.IsPerfectCube(number); Assert.False(result); }
[Fact] void TestIntMinValueDoesNotThrow() { var number = int.MinValue; var result = Method_id_318.IsPerfectCube(number); Assert.False(result); }
[Fact] void TestIntMaxValueReturnsFalse() { var number = int.MaxValue; var result = Method_id_318.IsPerfectCube(number); Assert.False(result); }
[Fact] void TestLargePerfectCubeReturnsTrue() { var number = 2146689000; var result = Method_id_318.IsPerfectCube(number); Assert.True(result); }

    }
}
