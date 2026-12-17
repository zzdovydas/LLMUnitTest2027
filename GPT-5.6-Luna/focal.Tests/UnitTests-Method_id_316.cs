using Xunit;

namespace focal.Tests
{
    public class Method_id_316Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestModulusOneReturnsZero() { var sut = new Method_id_316(); var result = sut.ModularPow(7, 4, 1); Assert.Equal(0, result); }
[Fact] public void TestZeroModulusThrowsArgumentException() { var sut = new Method_id_316(); var exception = Assert.Throws<ArgumentException>(() => sut.ModularPow(2, 3, 0)); Assert.Equal("0 is not a positive integer", exception.Message); }
[Fact] public void TestNegativeModulusThrowsArgumentException() { var sut = new Method_id_316(); var exception = Assert.Throws<ArgumentException>(() => sut.ModularPow(2, 3, -5)); Assert.Equal("-5 is not a positive integer", exception.Message); }
[Fact] public void TestPositiveExponentReturnsModularPower() { var sut = new Method_id_316(); var result = sut.ModularPow(2, 3, 5); Assert.Equal(3, result); }
[Fact] public void TestZeroExponentReturnsOne() { var sut = new Method_id_316(); var result = sut.ModularPow(10, 0, 7); Assert.Equal(1, result); }
[Fact] public void TestNegativeExponentReturnsOne() { var sut = new Method_id_316(); var result = sut.ModularPow(10, -2, 7); Assert.Equal(1, result); }
[Fact] public void TestZeroBaseWithPositiveExponentReturnsZero() { var sut = new Method_id_316(); var result = sut.ModularPow(0, 3, 7); Assert.Equal(0, result); }
[Fact] public void TestNegativeBaseReturnsNegativeRemainder() { var sut = new Method_id_316(); var result = sut.ModularPow(-2, 3, 5); Assert.Equal(-3, result); }

    }
}
