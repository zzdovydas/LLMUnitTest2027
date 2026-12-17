using Xunit;

namespace focal.Tests
{
    public class Method_id_324Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindGcdBothZeroReturnsZero() { var instance = new Method_id_324(); int result = instance.FindGcd(0, 0); Assert.Equal(0, result); }
[Theory] [InlineData(0, 7, 7)] [InlineData(10, 0, 10)] [InlineData(0, -9, 9)] public void FindGcdOneZeroReturnsOther(int u, int v, int expected) { var instance = new Method_id_324(); int result = instance.FindGcd(u, v); Assert.Equal(expected, result); }
[Theory] [InlineData(54, 24, 6)] [InlineData(-54, 24, 6)] [InlineData(54, -24, 6)] [InlineData(-54, -24, 6)] public void FindGcdHandlesNegativeInputsAndComputesGcd(int u, int v, int expected) { var instance = new Method_id_324(); int result = instance.FindGcd(u, v); Assert.Equal(expected, result); }
[Fact] public void FindGcdCoprimeNumbersReturnsOne() { var instance = new Method_id_324(); int result = instance.FindGcd(35, 64); Assert.Equal(1, result); }
[Fact] public void FindGcdSameNumbersReturnsNumber() { var instance = new Method_id_324(); int result = instance.FindGcd(12, 12); Assert.Equal(12, result); }
[Fact] public void FindGcdOneIsOneReturnsOne() { var instance = new Method_id_324(); int result = instance.FindGcd(1, 13); Assert.Equal(1, result); }
[Fact] public void FindGcdLargeNumbersReturnsCorrectGcd() { var instance = new Method_id_324(); int result = instance.FindGcd(123456, 789012); Assert.Equal(12, result); }
[Fact] public void FindGcdNegativeOneAndPositiveReturnsOne() { var instance = new Method_id_324(); int result = instance.FindGcd(-1, 5); Assert.Equal(1, result); }
[Fact] public void FindGcdOddAndEvenProperlyHandlesPowersOfTwo() { var instance = new Method_id_324(); int result = instance.FindGcd(24, 15); Assert.Equal(3, result); }
[Fact] public void FindGcdReturnsGcdForPowerOfTwoInputs() { var instance = new Method_id_324(); int result = instance.FindGcd(32, 8); Assert.Equal(8, result); }

    }
}
