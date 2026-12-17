using Xunit;

namespace focal.Tests
{
    public class Method_id_316Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestModulusIsOneReturnsZero() { var instance = new Method_id_316(); var result = instance.ModularPow(5, 3, 1); Assert.Equal(0, result); }
[Fact] public void TestModulusIsZeroThrowsArgumentException() { var instance = new Method_id_316(); Assert.Throws<ArgumentException>(() => instance.ModularPow(5, 3, 0)); }
[Fact] public void TestModulusIsNegativeThrowsArgumentException() { var instance = new Method_id_316(); Assert.Throws<ArgumentException>(() => instance.ModularPow(5, 3, -1)); }
[Fact] public void TestExponentIsZeroReturnsOne() { var instance = new Method_id_316(); var result = instance.ModularPow(5, 0, 3); Assert.Equal(1, result); }
[Theory] [InlineData(2, 3, 5, 3)] [InlineData(3, 4, 7, 4)] [InlineData(10, 5, 11, 10)] [InlineData(5, 1, 3, 2)] public void TestValidInputsReturnCorrectResult(int b, int e, int m, int expected) { var instance = new Method_id_316(); var result = instance.ModularPow(b, e, m); Assert.Equal(expected, result); }

    }
}
