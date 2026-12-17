using Xunit;

namespace focal.Tests
{
    public class Method_id_318Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPositivePerfectCubeReturnsTrue() { var result = Method_id_318.IsPerfectCube(27); Assert.True(result); }
[Fact] internal void TestNegativePerfectCubeReturnsTrue() { var result = Method_id_318.IsPerfectCube(-27); Assert.True(result); }
[Fact] internal void TestPositiveNonPerfectCubeReturnsFalse() { var result = Method_id_318.IsPerfectCube(26); Assert.False(result); }
[Fact] internal void TestNegativeNonPerfectCubeReturnsFalse() { var result = Method_id_318.IsPerfectCube(-26); Assert.False(result); }
[Fact] internal void TestZeroReturnsTrue() { var result = Method_id_318.IsPerfectCube(0); Assert.True(result); }
[Fact] internal void TestOneReturnsTrue() { var result = Method_id_318.IsPerfectCube(1); Assert.True(result); }
[Fact] internal void TestNegativeOneReturnsTrue() { var result = Method_id_318.IsPerfectCube(-1); Assert.True(result); }
[Fact] internal void TestEightReturnsTrue() { var result = Method_id_318.IsPerfectCube(8); Assert.True(result); }
[Fact] internal void TestNegativeEightReturnsTrue() { var result = Method_id_318.IsPerfectCube(-8); Assert.True(result); }
[Fact] internal void TestLargePerfectCubeReturnsTrue() { var result = Method_id_318.IsPerfectCube(1000); Assert.True(result); }
[Fact] internal void TestLargeNegativePerfectCubeReturnsTrue() { var result = Method_id_318.IsPerfectCube(-1000); Assert.True(result); }
[Fact] internal void TestTwoReturnsFalse() { var result = Method_id_318.IsPerfectCube(2); Assert.False(result); }
[Fact] internal void TestSixtyFourReturnsTrue() { var result = Method_id_318.IsPerfectCube(64); Assert.True(result); }
[Fact] internal void TestOneTwentyFiveReturnsTrue() { var result = Method_id_318.IsPerfectCube(125); Assert.True(result); }
[Fact] internal void TestOneTwentySixReturnsFalse() { var result = Method_id_318.IsPerfectCube(126); Assert.False(result); }

    }
}
