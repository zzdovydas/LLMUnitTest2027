using Xunit;

namespace focal.Tests
{
    public class Method_id_371Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestExactSquareReturnsTrue() { BigInteger number = new BigInteger(16); BigInteger root = new BigInteger(4); bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestUpperBoundReturnsTrue() { BigInteger number = new BigInteger(24); BigInteger root = new BigInteger(4); bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestAboveUpperBoundReturnsFalse() { BigInteger number = new BigInteger(25); BigInteger root = new BigInteger(4); bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestBelowLowerBoundReturnsFalse() { BigInteger number = new BigInteger(15); BigInteger root = new BigInteger(4); bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestZeroInputsReturnsTrue() { BigInteger number = new BigInteger(0); BigInteger root = new BigInteger(0); bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestNegativeNumberReturnsFalse() { BigInteger number = new BigInteger(-1); BigInteger root = new BigInteger(0); bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }

    }
}
