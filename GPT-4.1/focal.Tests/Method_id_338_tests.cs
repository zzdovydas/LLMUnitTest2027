using Xunit;

namespace focal.Tests
{
    public class Method_id_338Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumberToTestIsOneReturnsTrue() { var result = Method_id_338.IsPrime(1, 5); Assert.True(result); }
[Fact] public void TestTimesToCheckIsOneReturnsTrue() { var result = Method_id_338.IsPrime(7, 1); Assert.True(result); }
[Fact] public void TestNonPrimeReturnsFalse() { var result = Method_id_338.IsPrime(9, 10); Assert.False(result); }
[Fact] public void TestPrimeLikelyReturnsTrue() { var result = Method_id_338.IsPrime(7, 10); Assert.True(result); }
[Fact] public void TestNegativeNumberReturnsTrue() { var result = Method_id_338.IsPrime(-7, 5); Assert.True(result); }
[Fact] public void TestZeroReturnsTrue() { var result = Method_id_338.IsPrime(0, 3); Assert.True(result); }

    }
}
