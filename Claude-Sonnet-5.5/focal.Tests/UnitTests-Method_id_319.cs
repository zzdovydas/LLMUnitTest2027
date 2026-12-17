using Xunit;

namespace focal.Tests
{
    public class Method_id_319Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0)] [InlineData(1)] [InlineData(8)] [InlineData(27)] [InlineData(64)] [InlineData(1000)] public void TestPerfectCubesReturnTrue(int number) { bool result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.True(result); }
[Theory] [InlineData(-1)] [InlineData(-8)] [InlineData(-27)] [InlineData(-125)] public void TestNegativePerfectCubesReturnTrue(int number) { bool result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.True(result); }
[Theory] [InlineData(2)] [InlineData(7)] [InlineData(9)] [InlineData(26)] [InlineData(28)] [InlineData(100)] [InlineData(999)] public void TestNonCubesReturnFalse(int number) { bool result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.False(result); }
[Theory] [InlineData(-2)] [InlineData(-9)] [InlineData(-26)] [InlineData(-100)] public void TestNegativeNonCubesReturnFalse(int number) { bool result = Method_id_319.IsPerfectCubeBinarySearch(number); Assert.False(result); }

    }
}
