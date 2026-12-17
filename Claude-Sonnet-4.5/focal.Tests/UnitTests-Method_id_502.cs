using Xunit;

namespace focal.Tests
{
    public class Method_id_502Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestMultiplyWithPositiveNumbers() { var instance = new Method_id_502(); var result = instance.Multiply(5, 3); Assert.Equal(15, result); }
[Fact] internal void TestMultiplyWithZeroAsSecondNumber() { var instance = new Method_id_502(); var result = instance.Multiply(5, 0); Assert.Equal(0, result); }
[Fact] internal void TestMultiplyWithZeroAsFirstNumber() { var instance = new Method_id_502(); var result = instance.Multiply(0, 5); Assert.Equal(0, result); }
[Fact] internal void TestMultiplyWithBothZeros() { var instance = new Method_id_502(); var result = instance.Multiply(0, 0); Assert.Equal(0, result); }
[Fact] internal void TestMultiplyWithOddSecondNumber() { var instance = new Method_id_502(); var result = instance.Multiply(4, 7); Assert.Equal(28, result); }
[Fact] internal void TestMultiplyWithEvenSecondNumber() { var instance = new Method_id_502(); var result = instance.Multiply(3, 8); Assert.Equal(24, result); }
[Fact] internal void TestMultiplyWithOneAsSecondNumber() { var instance = new Method_id_502(); var result = instance.Multiply(10, 1); Assert.Equal(10, result); }
[Fact] internal void TestMultiplyWithOneAsFirstNumber() { var instance = new Method_id_502(); var result = instance.Multiply(1, 10); Assert.Equal(10, result); }
[Fact] internal void TestMultiplyWithLargeNumbers() { var instance = new Method_id_502(); var result = instance.Multiply(100, 200); Assert.Equal(20000, result); }
[Fact] internal void TestMultiplyWithPowerOfTwo() { var instance = new Method_id_502(); var result = instance.Multiply(16, 4); Assert.Equal(64, result); }
[Fact] internal void TestMultiplyBothOnesReturnsOne() { var instance = new Method_id_502(); var result = instance.Multiply(1, 1); Assert.Equal(1, result); }
[Fact] internal void TestMultiplySecondNumberBecomesOddInLoop() { var instance = new Method_id_502(); var result = instance.Multiply(6, 5); Assert.Equal(30, result); }

    }
}
