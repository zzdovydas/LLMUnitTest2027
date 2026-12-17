using Xunit;

namespace focal.Tests
{
    public class Method_id_318Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0, true)] [InlineData(1, true)] [InlineData(8, true)] [InlineData(27, true)] [InlineData(64, true)] [InlineData(-1, true)] [InlineData(-8, true)] [InlineData(-27, true)] [InlineData(-64, true)] [InlineData(2, false)] [InlineData(-2, false)] [InlineData(26, false)] [InlineData(9, false)] public void TestIsPerfectCubeVariousCases(int input, bool expected) { var result = Method_id_318.IsPerfectCube(input); Assert.Equal(expected, result); }
[Theory] [InlineData(2146689000, true)] [InlineData(-2146689000, true)] [InlineData(2147483647, false)] public void TestIsPerfectCubeLargeNumbers(int input, bool expected) { var result = Method_id_318.IsPerfectCube(input); Assert.Equal(expected, result); }

    }
}
