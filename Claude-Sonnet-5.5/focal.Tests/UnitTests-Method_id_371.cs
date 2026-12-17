using Xunit;

namespace focal.Tests
{
    public class Method_id_371Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumberEqualsLowerBoundReturnsTrue() { var number = new BigInteger(25); var root = new BigInteger(5); var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestNumberEqualsUpperBoundReturnsTrue() { var number = new BigInteger(35); var root = new BigInteger(5); var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestNumberBetweenBoundsReturnsTrue() { var number = new BigInteger(30); var root = new BigInteger(5); var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestNumberBelowLowerBoundReturnsFalse() { var number = new BigInteger(24); var root = new BigInteger(5); var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestNumberAboveUpperBoundReturnsFalse() { var number = new BigInteger(36); var root = new BigInteger(5); var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestZeroNumberZeroRootReturnsTrue() { var result = Method_id_371.IsSquareRoot(BigInteger.Zero, BigInteger.Zero); Assert.True(result); }
[Fact] public void TestNonZeroNumberZeroRootReturnsFalse() { var result = Method_id_371.IsSquareRoot(BigInteger.One, BigInteger.Zero); Assert.False(result); }
[Fact] public void TestLargeBigIntegerWithinBoundsReturnsTrue() { var root = BigInteger.Pow(10, 30); var number = root * root + root; var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestNegativeRootUsesSquaredLowerBound() { var number = new BigInteger(25); var root = new BigInteger(-5); var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }

    }
}
