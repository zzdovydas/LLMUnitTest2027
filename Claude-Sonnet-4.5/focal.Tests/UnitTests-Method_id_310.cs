using Xunit;

namespace focal.Tests
{
    public class Method_id_310Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPositiveNumbersAddition() { int first = 5; int second = 3; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(8, result); }
[Fact] internal void TestZeroAsFirstNumber() { int first = 0; int second = 10; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(10, result); }
[Fact] internal void TestZeroAsSecondNumber() { int first = 10; int second = 0; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(10, result); }
[Fact] internal void TestBothNumbersZero() { int first = 0; int second = 0; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(0, result); }
[Fact] internal void TestNegativeNumbers() { int first = -5; int second = -3; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(-8, result); }
[Fact] internal void TestPositiveAndNegativeNumber() { int first = 10; int second = -5; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(5, result); }
[Fact] internal void TestNegativeAndPositiveNumber() { int first = -10; int second = 5; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(-5, result); }
[Fact] internal void TestLargePositiveNumbers() { int first = 1000000; int second = 2000000; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(3000000, result); }
[Fact] internal void TestMaxIntValue() { int first = int.MaxValue; int second = 0; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(int.MaxValue, result); }
[Fact] internal void TestMinIntValue() { int first = int.MinValue; int second = 0; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(int.MinValue, result); }
[Fact] internal void TestSingleBitNumbers() { int first = 1; int second = 1; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(2, result); }
[Fact] internal void TestMultipleIterationsRequired() { int first = 15; int second = 7; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(22, result); }
[Fact] internal void TestPowerOfTwo() { int first = 16; int second = 16; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(32, result); }
[Fact] internal void TestNegativeResultFromPositiveAndNegative() { int first = 5; int second = -10; int result = Method_id_310.CalculateAdditionWithoutArithmetic(first, second); Assert.Equal(-5, result); }

    }
}
