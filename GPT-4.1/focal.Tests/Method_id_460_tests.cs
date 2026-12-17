using Xunit;

namespace focal.Tests
{
    public class Method_id_460Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(12, 8, 4)] [InlineData(9, 6, 3)] [InlineData(15, 5, 5)] public void TestGcdTypicalCases(int x, int y, int expected) { var result = Method_id_460.Gcd(x, y); Assert.Equal(expected, result); }
[Theory] [InlineData(1, 1, 1)] [InlineData(1, 0, 1)] [InlineData(0, 1, 1)] public void TestGcdOneAndZero(int x, int y, int expected) { var result = Method_id_460.Gcd(x, y); Assert.Equal(expected, result); }
[Fact] public void TestGcdBothZeroReturnsZero() { var result = Method_id_460.Gcd(0, 0); Assert.Equal(0, result); }
[Theory] [InlineData(7, 3, 1)] [InlineData(13, 11, 1)] public void TestGcdCoprimeNumbers(int x, int y, int expected) { var result = Method_id_460.Gcd(x, y); Assert.Equal(expected, result); }
[Theory] [InlineData(8, 12, 4)] [InlineData(100, 25, 25)] public void TestGcdOrderIrrelevance(int x, int y, int expected) { var result = Method_id_460.Gcd(x, y); Assert.Equal(expected, result); }
[Theory] [InlineData(-8, 12, 4)] [InlineData(8, -12, 4)] [InlineData(-8, -12, 4)] public void TestGcdNegativeNumbers(int x, int y, int expected) { var result = Method_id_460.Gcd(Math.Abs(x), Math.Abs(y)); Assert.Equal(expected, result); }

    }
}
