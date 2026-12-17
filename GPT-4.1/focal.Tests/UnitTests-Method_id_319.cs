using Xunit;

namespace focal.Tests
{
    public class Method_id_319Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPositivePerfectCubeReturnsTrue() { int input = 27; bool result = Method_id_319.IsPerfectCubeBinarySearch(input); Assert.True(result); }
[Fact] public void TestNegativePerfectCubeReturnsTrue() { int input = -8; bool result = Method_id_319.IsPerfectCubeBinarySearch(input); Assert.True(result); }
[Fact] public void TestZeroReturnsTrue() { int input = 0; bool result = Method_id_319.IsPerfectCubeBinarySearch(input); Assert.True(result); }
[Fact] public void TestNonPerfectCubeReturnsFalse() { int input = 20; bool result = Method_id_319.IsPerfectCubeBinarySearch(input); Assert.False(result); }
[Fact] public void TestOneReturnsTrue() { int input = 1; bool result = Method_id_319.IsPerfectCubeBinarySearch(input); Assert.True(result); }
[Fact] public void TestNegativeNonPerfectCubeReturnsFalse() { int input = -7; bool result = Method_id_319.IsPerfectCubeBinarySearch(input); Assert.False(result); }

    }
}
