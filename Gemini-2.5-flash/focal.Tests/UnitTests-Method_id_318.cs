using Xunit;

namespace focal.Tests
{
    public class Method_id_318Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(1)] [InlineData(8)] [InlineData(27)] [InlineData(64)] [InlineData(125)] [InlineData(2146689000)] public void IsPerfectCubeReturnsTrueForPositivePerfectCubes(int number) { bool result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Theory] [InlineData(-1)] [InlineData(-8)] [InlineData(-27)] [InlineData(-64)] [InlineData(-125)] [InlineData(-2146689000)] public void IsPerfectCubeReturnsTrueForNegativePerfectCubes(int number) { bool result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Fact] public void IsPerfectCubeReturnsTrueForZero() { int number = 0; bool result = Method_id_318.IsPerfectCube(number); Assert.True(result); }
[Theory] [InlineData(2)] [InlineData(7)] [InlineData(9)] [InlineData(26)] [InlineData(28)] [InlineData(2147483647)] public void IsPerfectCubeReturnsFalseForPositiveNonPerfectCubes(int number) { bool result = Method_id_318.IsPerfectCube(number); Assert.False(result); }
[Theory] [InlineData(-2)] [InlineData(-7)] [InlineData(-9)] [InlineData(-26)] [InlineData(-28)] [InlineData(-2147483648)] public void IsPerfectCubeReturnsFalseForNegativeNonPerfectCubes(int number) { bool result = Method_id_318.IsPerfectCube(number); Assert.False(result); }

    }
}
