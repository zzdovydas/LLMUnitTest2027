using Xunit;

namespace focal.Tests
{
    public class Method_id_371Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLowerBoundaryReturnsTrue() { var number = new System.Numerics.BigInteger(9); var root = new System.Numerics.BigInteger(3); var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestUpperBoundaryReturnsTrue() { var number = new System.Numerics.BigInteger(15); var root = new System.Numerics.BigInteger(3); var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestValueWithinBoundsReturnsTrue() { var number = new System.Numerics.BigInteger(12); var root = new System.Numerics.BigInteger(3); var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestValueBelowLowerBoundaryReturnsFalse() { var number = new System.Numerics.BigInteger(-1); var root = new System.Numerics.BigInteger(3); var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestValueAboveUpperBoundaryReturnsFalse() { var number = new System.Numerics.BigInteger(16); var root = new System.Numerics.BigInteger(3); var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestZeroRootAtExactBoundaryReturnsTrue() { var number = System.Numerics.BigInteger.Zero; var root = System.Numerics.BigInteger.Zero; var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestZeroRootAboveBoundaryReturnsFalse() { var number = System.Numerics.BigInteger.One; var root = System.Numerics.BigInteger.Zero; var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestNegativeRootReturnsFalse() { var number = new System.Numerics.BigInteger(9); var root = new System.Numerics.BigInteger(-3); var result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestLargeBigIntegersAtUpperBoundaryReturnTrue() { var root = System.Numerics.BigInteger.Parse("100000000000000000000000000000000000000000000000000000000000000"); var number = root * root + root + root; var result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }

    }
}
