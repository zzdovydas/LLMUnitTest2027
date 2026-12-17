using Xunit;

namespace focal.Tests
{
    public class Method_id_316Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestModularPowModulusIsOne() { Method_id_316 instance = new Method_id_316(); int b = 5; int e = 3; int m = 1; int result = instance.ModularPow(b, e, m); Assert.Equal(0, result); }
[Fact] public void TestModularPowModulusIsZeroThrowsArgumentException() { Method_id_316 instance = new Method_id_316(); int b = 5; int e = 3; int m = 0; ArgumentException ex = Assert.Throws<ArgumentException>(() => instance.ModularPow(b, e, m)); Assert.Contains("is not a positive integer", ex.Message); }
[Fact] public void TestModularPowModulusIsNegativeThrowsArgumentException() { Method_id_316 instance = new Method_id_316(); int b = 5; int e = 3; int m = -5; ArgumentException ex = Assert.Throws<ArgumentException>(() => instance.ModularPow(b, e, m)); Assert.Contains("is not a positive integer", ex.Message); }
[Fact] public void TestModularPowExponentIsZero() { Method_id_316 instance = new Method_id_316(); int b = 5; int e = 0; int m = 7; int result = instance.ModularPow(b, e, m); Assert.Equal(1, result); }
[Fact] public void TestModularPowStandardPositiveValues() { Method_id_316 instance = new Method_id_316(); int b = 2; int e = 3; int m = 5; int result = instance.ModularPow(b, e, m); Assert.Equal(3, result); }
[Fact] public void TestModularPowBaseIsOne() { Method_id_316 instance = new Method_id_316(); int b = 1; int e = 10; int m = 7; int result = instance.ModularPow(b, e, m); Assert.Equal(1, result); }
[Fact] public void TestModularPowBaseIsZeroPositiveExponent() { Method_id_316 instance = new Method_id_316(); int b = 0; int e = 5; int m = 10; int result = instance.ModularPow(b, e, m); Assert.Equal(0, result); }
[Fact] public void TestModularPowBaseIsZeroExponentIsZero() { Method_id_316 instance = new Method_id_316(); int b = 0; int e = 0; int m = 10; int result = instance.ModularPow(b, e, m); Assert.Equal(1, result); }
[Fact] public void TestModularPowNegativeBase() { Method_id_316 instance = new Method_id_316(); int b = -2; int e = 3; int m = 5; int result = instance.ModularPow(b, e, m); Assert.Equal(-3, result); }
[Fact] public void TestModularPowIntermediateProductOverflows() { Method_id_316 instance = new Method_id_316(); int b = 100000; int e = 2; int m = 1000000000; int result = instance.ModularPow(b, e, m); Assert.Equal(410065408, result); }
[Fact] public void TestModularPowPrimeModulus() { Method_id_316 instance = new Method_id_316(); int b = 3; int e = 4; int m = 7; int result = instance.ModularPow(b, e, m); Assert.Equal(4, result); }

    }
}
