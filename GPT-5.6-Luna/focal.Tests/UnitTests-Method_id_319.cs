using Xunit;

namespace focal.Tests
{
    public class Method_id_319Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroIsPerfectCube() { var number = 0; var result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.True(result); }
[Fact] public void TestPositivePerfectCubeReturnsTrue() { var number = 8; var result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.True(result); }
[Fact] public void TestNegativePerfectCubeReturnsTrue() { var number = -8; var result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.True(result); }
[Fact] public void TestPositiveNonPerfectCubeReturnsFalse() { var number = 2; var result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.False(result); }
[Fact] public void TestNegativeNonPerfectCubeReturnsFalse() { var number = -2; var result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.False(result); }

    }
}
