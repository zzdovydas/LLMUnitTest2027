using Xunit;

namespace focal.Tests
{
    public class Method_id_371Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumberAtLowerBoundReturnsTrue() { var number = new System.Numerics.BigInteger(9); var root = new System.Numerics.BigInteger(3); var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestNumberAboveUpperBoundReturnsFalse() { var root = new System.Numerics.BigInteger(3); var number = root * root + root + root + 1; var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestNumberBelowLowerBoundReturnsFalse() { var root = new System.Numerics.BigInteger(3); var number = root * root - 1; var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestNumberAtUpperBoundReturnsTrue() { var root = new System.Numerics.BigInteger(3); var number = root * root + root + root; var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestZeroRootAndZeroNumberReturnsTrue() { var root = new System.Numerics.BigInteger(0); var number = new System.Numerics.BigInteger(0); var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestNegativeRootReturnsFalse() { var root = new System.Numerics.BigInteger(-3); var number = root * root; var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestNegativeNumberWithPositiveRootReturnsFalse() { var root = new System.Numerics.BigInteger(3); var number = new System.Numerics.BigInteger(-1); var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }

    }
}
