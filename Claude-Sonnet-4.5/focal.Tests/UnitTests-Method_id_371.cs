using Xunit;

namespace focal.Tests
{
    public class Method_id_371Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPerfectSquareRootReturnsTrue() { BigInteger number = new BigInteger(16); BigInteger root = new BigInteger(4); bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] internal void TestNumberEqualsLowerBoundReturnsTrue() { BigInteger root = new BigInteger(5); BigInteger number = root * root; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] internal void TestNumberEqualsUpperBoundReturnsTrue() { BigInteger root = new BigInteger(5); BigInteger lowerBound = root * root; BigInteger number = lowerBound + root + root; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] internal void TestNumberBelowLowerBoundReturnsFalse() { BigInteger root = new BigInteger(5); BigInteger lowerBound = root * root; BigInteger number = lowerBound - 1; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] internal void TestNumberAboveUpperBoundReturnsFalse() { BigInteger root = new BigInteger(5); BigInteger lowerBound = root * root; BigInteger number = lowerBound + root + root + 1; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] internal void TestNumberBetweenBoundsReturnsTrue() { BigInteger root = new BigInteger(10); BigInteger lowerBound = root * root; BigInteger number = lowerBound + 10; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] internal void TestZeroRootAndZeroNumberReturnsTrue() { BigInteger number = BigInteger.Zero; BigInteger root = BigInteger.Zero; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] internal void TestOneRootAndOneNumberReturnsTrue() { BigInteger number = BigInteger.One; BigInteger root = BigInteger.One; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] internal void TestLargeNumbersReturnsTrue() { BigInteger root = new BigInteger(1000000); BigInteger number = root * root; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] internal void TestNegativeRootWithPositiveNumber() { BigInteger root = new BigInteger(-5); BigInteger lowerBound = root * root; BigInteger number = lowerBound; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] internal void TestNegativeNumberReturnsFalse() { BigInteger number = new BigInteger(-16); BigInteger root = new BigInteger(4); bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }

    }
}
