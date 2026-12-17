using Xunit;

namespace focal.Tests
{
    public class Method_id_318Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0)] [InlineData(1)] [InlineData(8)] [InlineData(27)] [InlineData(64)] [InlineData(1000)] public void TestPositivePerfectCubesReturnTrue(int number) { bool result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Theory] [InlineData(-1)] [InlineData(-8)] [InlineData(-27)] [InlineData(-125)] public void TestNegativePerfectCubesReturnTrue(int number) { bool result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Theory] [InlineData(2)] [InlineData(9)] [InlineData(26)] [InlineData(100)] [InlineData(1001)] public void TestPositiveNonCubesReturnFalse(int number) { bool result = Method_id_318.IsPerfectCube(number); Assert.False(result); }
[Theory] [InlineData(-2)] [InlineData(-9)] [InlineData(-28)] [InlineData(-100)] public void TestNegativeNonCubesReturnFalse(int number) { bool result = Method_id_318.IsPerfectCube(number); Assert.False(result); }

    }
}
