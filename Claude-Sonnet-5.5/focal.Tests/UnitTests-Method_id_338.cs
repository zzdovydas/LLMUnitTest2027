using Xunit;

namespace focal.Tests
{
    public class Method_id_338Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrimeNumberReturnsTrue() { int number = 7; int times = 10; bool result = Method_id_338.IsPrime(number, times); Assert.True(result); }
[Theory] [InlineData(3)] [InlineData(5)] [InlineData(13)] [InlineData(101)] [InlineData(7919)] public void TestVariousPrimesReturnTrue(int number) { int times = 20; bool result = Method_id_338.IsPrime(number, times); Assert.True(result); }
[Fact] public void TestSmallestPrimeTwoReturnsTrue() { int number = 2; int times = 10; bool result = Method_id_338.IsPrime(number, times); Assert.True(result); }
[Fact] public void TestCompositeNumberReturnsFalse() { int number = 100; int times = 100; bool result = Method_id_338.IsPrime(number, times); Assert.False(result); }
[Fact] public void TestSmallCompositeFourReturnsFalse() { int number = 4; int times = 100; bool result = Method_id_338.IsPrime(number, times); Assert.False(result); }
[Fact] public void TestCarmichaelNumberReturnsFalse() { int number = 561; int times = 200; bool result = Method_id_338.IsPrime(number, times); Assert.False(result); }
[Fact] public void TestTimesToCheckOneSkipsLoopAndReturnsTrue() { int number = 4; int times = 1; bool result = Method_id_338.IsPrime(number, times); Assert.True(result); }
[Fact] public void TestTimesToCheckZeroReturnsTrue() { int number = 100; int times = 0; bool result = Method_id_338.IsPrime(number, times); Assert.True(result); }
[Fact] public void TestNegativeTimesToCheckReturnsTrue() { int number = 100; int times = -5; bool result = Method_id_338.IsPrime(number, times); Assert.True(result); }
[Fact] public void TestZeroNumberWithLoopThrowsArgumentOutOfRangeException() { int number = 0; int times = 5; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_338.IsPrime(number, times)); }
[Fact] public void TestNegativeNumberWithLoopThrowsArgumentOutOfRangeException() { int number = -7; int times = 5; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_338.IsPrime(number, times)); }
[Fact] public void TestZeroNumberWithNoLoopReturnsTrue() { int number = 0; int times = 1; bool result = Method_id_338.IsPrime(number, times); Assert.True(result); }

    }
}
