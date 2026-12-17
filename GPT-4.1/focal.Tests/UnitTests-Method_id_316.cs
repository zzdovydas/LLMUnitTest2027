using Xunit;

namespace focal.Tests
{
    public class Method_id_316Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ModularPowWhenMEqualsOneReturnsZero() { var instance = new Method_id_316(); int result = instance.ModularPow(5, 10, 1); Assert.Equal(0, result); }
[Fact] public void ModularPowWhenMLessThanOrEqualZeroThrowsArgumentException() { var instance = new Method_id_316(); var ex = Assert.Throws<ArgumentException>(() => instance.ModularPow(3, 4, 0)); Assert.Equal("0 is not a positive integer", ex.Message); }
[Fact] public void ModularPowCalculatesCorrectlyForPositiveValues() { var instance = new Method_id_316(); int result = instance.ModularPow(2, 3, 5); Assert.Equal(3, result); }
[Fact] public void ModularPowWithZeroExponentReturnsOneModuloM() { var instance = new Method_id_316(); int result = instance.ModularPow(7, 0, 13); Assert.Equal(1, result); }
[Fact] public void ModularPowWithNegativeBaseCalculatesCorrectly() { var instance = new Method_id_316(); int result = instance.ModularPow(-2, 3, 5); Assert.Equal(2, result); }
[Fact] public void ModularPowWithExponentOneReturnsBaseModuloM() { var instance = new Method_id_316(); int result = instance.ModularPow(7, 1, 4); Assert.Equal(3, result); }

    }
}
