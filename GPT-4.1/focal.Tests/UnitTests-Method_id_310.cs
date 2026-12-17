using Xunit;

namespace focal.Tests
{
    public class Method_id_310Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0, 0, 0)] [InlineData(5, 7, 12)] [InlineData(-5, -7, -12)] [InlineData(-5, 7, 2)] [InlineData(7, -5, 2)] [InlineData(123456, 654321, 777777)] [InlineData(int.MaxValue, 0, int.MaxValue)] [InlineData(0, int.MinValue, int.MinValue)] [InlineData(int.MaxValue, 1, int.MinValue)] [InlineData(-1, 1, 0)] public void TestCalculateAdditionWithoutArithmeticVariousCases(int a, int b, int expected) { var result = Method_id_310.CalculateAdditionWithoutArithmetic(a, b); Assert.Equal(expected, result); }

    }
}
