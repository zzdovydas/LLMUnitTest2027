using Xunit;

namespace focal.Tests
{
    public class Method_id_316Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestModulusOneReturnsZero() { var instance = new Method_id_316(); int result = instance.ModularPow(5, 3, 1); Assert.Equal(0, result); }
[Theory] [InlineData(0)] [InlineData(-1)] [InlineData(-10)] public void TestNonPositiveModulusThrowsArgumentException(int m) { var instance = new Method_id_316(); Assert.Throws<ArgumentException>(() => instance.ModularPow(2, 3, m)); }
[Fact] public void TestNegativeModulusExceptionMessage() { var instance = new Method_id_316(); var ex = Assert.Throws<ArgumentException>(() => instance.ModularPow(2, 3, -5)); Assert.Equal("-5 is not a positive integer", ex.Message); }
[Fact] public void TestZeroExponentReturnsOne() { var instance = new Method_id_316(); int result = instance.ModularPow(5, 0, 7); Assert.Equal(1, result); }
[Fact] public void TestNegativeExponentReturnsOne() { var instance = new Method_id_316(); int result = instance.ModularPow(5, -3, 7); Assert.Equal(1, result); }
[Theory] [InlineData(2, 3, 5, 3)] [InlineData(3, 4, 7, 4)] [InlineData(4, 13, 497, 445)] [InlineData(10, 2, 6, 4)] [InlineData(0, 5, 3, 0)] public void TestPositiveInputsReturnExpectedResult(int b, int e, int m, int expected) { var instance = new Method_id_316(); int result = instance.ModularPow(b, e, m); Assert.Equal(expected, result); }
[Fact] public void TestNegativeBaseReturnsNegativeRemainder() { var instance = new Method_id_316(); int result = instance.ModularPow(-2, 3, 5); Assert.Equal(-3, result); }

    }
}
