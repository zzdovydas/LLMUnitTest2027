using Xunit;

namespace focal.Tests
{
    public class Method_id_310Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothZeroReturnsZero() { int first = 0; int second = 0; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(0, result); }
[Fact] public void TestSecondZeroReturnsFirst() { int first = 5; int second = 0; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(5, result); }
[Fact] public void TestFirstZeroReturnsSecond() { int first = 0; int second = 7; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(7, result); }
[Theory] [InlineData(1, 2, 3)] [InlineData(5, 7, 12)] [InlineData(15, 17, 32)] [InlineData(100, 200, 300)] public void TestPositiveNumbersReturnsSum(int first, int second, int expected) { int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, result); }
[Theory] [InlineData(-1, -2, -3)] [InlineData(-5, -7, -12)] [InlineData(-100, -200, -300)] public void TestNegativeNumbersReturnsSum(int first, int second, int expected) { int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, result); }
[Theory] [InlineData(-5, 10, 5)] [InlineData(10, -5, 5)] [InlineData(5, -5, 0)] [InlineData(-10, 3, -7)] public void TestMixedSignNumbersReturnsSum(int first, int second, int expected) { int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, result); }
[Fact] public void TestMaxValuePlusOneOverflowsToMinValue() { int first = int.MaxValue; int second = 1; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(int.MinValue, result); }
[Fact] public void TestMinValuePlusMaxValueReturnsMinusOne() { int first = int.MinValue; int second = int.MaxValue; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(-1, result); }
[Fact] public void TestMinValuePlusMinValueOverflowsToZero() { int first = int.MinValue; int second = int.MinValue; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(0, result); }

    }
}
