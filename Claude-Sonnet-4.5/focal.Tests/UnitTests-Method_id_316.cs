using Xunit;

namespace focal.Tests
{
    public class Method_id_316Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestModulusEqualsOneReturnsZero() { var instance = new Method_id_316(); int result = instance.ModularPow(5, 3, 1); Assert.Equal(0, result); }
[Fact] public void TestModulusZeroThrowsArgumentException() { var instance = new Method_id_316(); var exception = Assert.Throws<ArgumentException>(() => instance.ModularPow(2, 3, 0)); Assert.Contains("is not a positive integer", exception.Message); }
[Fact] public void TestNegativeModulusThrowsArgumentException() { var instance = new Method_id_316(); var exception = Assert.Throws<ArgumentException>(() => instance.ModularPow(2, 3, -5)); Assert.Contains("is not a positive integer", exception.Message); }
[Fact] public void TestExponentZeroReturnsOne() { var instance = new Method_id_316(); int result = instance.ModularPow(5, 0, 7); Assert.Equal(1, result); }
[Fact] public void TestBasicModularExponentiation() { var instance = new Method_id_316(); int result = instance.ModularPow(2, 3, 5); Assert.Equal(3, result); }
[Fact] public void TestLargerExponent() { var instance = new Method_id_316(); int result = instance.ModularPow(3, 5, 7); Assert.Equal(5, result); }
[Fact] public void TestBaseZero() { var instance = new Method_id_316(); int result = instance.ModularPow(0, 5, 7); Assert.Equal(0, result); }
[Fact] public void TestBaseOne() { var instance = new Method_id_316(); int result = instance.ModularPow(1, 100, 13); Assert.Equal(1, result); }
[Fact] public void TestNegativeBase() { var instance = new Method_id_316(); int result = instance.ModularPow(-2, 3, 5); Assert.Equal(2, result); }
[Fact] public void TestNegativeExponent() { var instance = new Method_id_316(); int result = instance.ModularPow(2, -1, 5); Assert.Equal(1, result); }
[Fact] public void TestLargeBaseWithSmallModulus() { var instance = new Method_id_316(); int result = instance.ModularPow(10, 2, 3); Assert.Equal(1, result); }
[Fact] public void TestBaseGreaterThanModulus() { var instance = new Method_id_316(); int result = instance.ModularPow(7, 3, 5); Assert.Equal(3, result); }

    }
}
