using Xunit;

namespace focal.Tests
{
    public class Method_id_338Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(2, 5, true)] [InlineData(3, 5, true)] [InlineData(5, 5, true)] [InlineData(4, 10, false)] [InlineData(9, 10, false)] [InlineData(15, 10, false)] public void TestIsPrimeValidInputsReturnsExpected(int number, int times, bool expected) { bool result = Method_id_338.IsPrime(number, times); Assert.Equal(expected, result); }
[Fact] public void TestIsPrimeTimesToCheckZeroReturnsTrue() { int number = 4; int times = 0; bool result = Method_id_338.IsPrime(number, times); Assert.True(result); }
[Fact] public void TestIsPrimeNumberOneTimesToCheckOneReturnsTrue() { int number = 1; int times = 1; bool result = Method_id_338.IsPrime(number, times); Assert.True(result); }
[Fact] public void TestIsPrimeNumberOneThrowsArgumentOutOfRangeException() { int number = 1; int times = 5; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_338.IsPrime(number, times)); }

    }
}
