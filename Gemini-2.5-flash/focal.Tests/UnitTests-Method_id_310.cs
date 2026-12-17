using Xunit;

namespace focal.Tests
{
    public class Method_id_310Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroAndZeroReturnsZero() { int first = 0; int second = 0; int expected = 0; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveNumbersNoCarry() { int first = 5; int second = 3; int expected = 8; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveNumbersWithCarry() { int first = 7; int second = 5; int expected = 12; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestFirstZeroReturnsSecond() { int first = 0; int second = 10; int expected = 10; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestSecondZeroReturnsFirst() { int first = 10; int second = 0; int expected = 10; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveAndNegativeResultPositive() { int first = 10; int second = -5; int expected = 5; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveAndNegativeResultNegative() { int first = 5; int second = -10; int expected = -5; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeAndNegative() { int first = -5; int second = -3; int expected = -8; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestMaxIntValueAndZero() { int first = int.MaxValue; int second = 0; int expected = int.MaxValue; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestMinIntValueAndZero() { int first = int.MinValue; int second = 0; int expected = int.MinValue; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestMaxIntValueAddOneOverflow() { int first = int.MaxValue; int second = 1; int expected = int.MinValue; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestMinIntValueSubtractOneUnderflow() { int first = int.MinValue; int second = -1; int expected = int.MaxValue; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestMaxIntValueAndNegative() { int first = int.MaxValue; int second = -1; int expected = int.MaxValue - 1; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestMinIntValueAndPositive() { int first = int.MinValue; int second = 1; int expected = int.MinValue + 1; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }
[Fact] public void TestLargeNumbers() { int first = 123456789; int second = 987654321; int expected = 1111111110; int actual = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(expected, actual); }

    }
}
