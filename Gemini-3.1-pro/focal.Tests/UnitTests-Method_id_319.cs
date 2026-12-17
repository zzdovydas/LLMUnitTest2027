using Xunit;

namespace focal.Tests
{
    public class Method_id_319Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativePerfectCubeReturnsTrue() { int number = -8; bool result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.True(result); }
[Fact] public void TestPositivePerfectCubeReturnsTrue() { int number = 8; bool result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.True(result); }
[Fact] public void TestPositiveNonPerfectCubeReturnsFalse() { int number = 9; bool result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.False(result); }
[Fact] public void TestZeroReturnsTrue() { int number = 0; bool result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.True(result); }

    }
}
