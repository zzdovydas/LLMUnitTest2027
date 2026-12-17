using Xunit;

namespace focal.Tests
{
    public class Method_id_460Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(12, 8, 4)] [InlineData(8, 12, 4)] [InlineData(17, 13, 1)] [InlineData(10, 10, 10)] [InlineData(7, 21, 7)] public void TestGcdReturnsExpectedValue(int x, int y, int expected) { int result = Method_id_460.Gcd(x, y); Assert.Equal(expected, result); }
[Theory] [InlineData(0, 5)] [InlineData(5, 0)] [InlineData(0, 0)] public void TestGcdWithZeroReturnsZero(int x, int y) { int result = Method_id_460.Gcd(x, y); Assert.Equal(0, result); }
[Theory] [InlineData(-5, 10)] [InlineData(10, -5)] [InlineData(-4, -6)] public void TestGcdWithNegativeNumbersReturnsNonPositive(int x, int y) { int result = Method_id_460.Gcd(x, y); Assert.True(result <= 0); }
[Fact] public void TestGcdWithOneReturnsOne() { int result = Method_id_460.Gcd(1, 100); Assert.Equal(1, result); }

    }
}
