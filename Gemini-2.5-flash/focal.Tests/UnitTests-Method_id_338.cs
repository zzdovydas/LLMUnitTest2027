using Xunit;

namespace focal.Tests
{
    public class Method_id_338Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIsPrimeForNumberZeroThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_338.IsPrime(0, 5)); }
[Fact] public void TestIsPrimeForNegativeNumberThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_338.IsPrime(-5, 5)); }
[Fact] public void TestIsPrimeWithZeroTimesToCheckReturnsTrue() { bool result = Method_id_338.IsPrime(7, 0); Assert.True(result); }
[Fact] public void TestIsPrimeSmallestPrimeNumberTwoReturnsTrue() { bool result = Method_id_338.IsPrime(2, 5); Assert.True(result); }
[Fact] public void TestIsPrimeSmallestOddPrimeNumberThreeReturnsTrue() { bool result = Method_id_338.IsPrime(3, 5); Assert.True(result); }
[Fact] public void TestIsPrimeKnownPrimeNumberSevenReturnsTrue() { bool result = Method_id_338.IsPrime(7, 5); Assert.True(result); }
[Fact] public void TestIsPrimeKnownPrimeNumberSeventeenReturnsTrue() { bool result = Method_id_338.IsPrime(17, 5); Assert.True(result); }
[Fact] public void TestIsPrimeKnownCompositeNumberFourReturnsFalse() { bool result = Method_id_338.IsPrime(4, 5); Assert.False(result); }
[Fact] public void TestIsPrimeKnownCompositeNumberSixReturnsFalse() { bool result = Method_id_338.IsPrime(6, 5); Assert.False(result); }
[Fact] public void TestIsPrimeKnownCompositeNumberNineReturnsFalse() { bool result = Method_id_338.IsPrime(9, 5); Assert.False(result); }
[Fact] public void TestIsPrimeKnownCompositeNumberTwentyFiveReturnsFalse() { bool result = Method_id_338.IsPrime(25, 5); Assert.False(result); }

    }
}
