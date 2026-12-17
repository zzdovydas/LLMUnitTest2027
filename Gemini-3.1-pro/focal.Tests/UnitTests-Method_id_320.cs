using Xunit;

namespace focal.Tests
{
    public class Method_id_320Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeNumberReturnsFalse() { int number = -4; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }
[Fact] public void TestZeroReturnsTrue() { int number = 0; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Theory] [InlineData(1)] [InlineData(4)] [InlineData(9)] [InlineData(16)] [InlineData(25)] public void TestPositivePerfectSquareReturnsTrue(int number) { int input = number; bool result = Method_id_320.IsPerfectSquare(input); Assert.True(result); }
[Theory] [InlineData(2)] [InlineData(3)] [InlineData(5)] [InlineData(10)] [InlineData(26)] public void TestPositiveNonPerfectSquareReturnsFalse(int number) { int input = number; bool result = Method_id_320.IsPerfectSquare(input); Assert.False(result); }

    }
}
