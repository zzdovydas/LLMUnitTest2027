using Xunit;

namespace focal.Tests
{
    public class Method_id_397Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyRangeReturnsZero() { var result = Method_id_397.PrimeNumberSets(5, 4); Assert.Equal(0, result); }
[Fact] public void TestZeroSetBitsFollowsImplementation() { var result = Method_id_397.PrimeNumberSets(0, 0); Assert.Equal(1, result); }
[Fact] public void TestOneSetBitIsSkipped() { var result = Method_id_397.PrimeNumberSets(1, 1); Assert.Equal(0, result); }
[Fact] public void TestTwoSetBitsAreCounted() { var result = Method_id_397.PrimeNumberSets(3, 3); Assert.Equal(1, result); }
[Fact] public void TestThreeSetBitsAreCounted() { var result = Method_id_397.PrimeNumberSets(7, 7); Assert.Equal(1, result); }
[Fact] public void TestCompositeSetBitsAreNotCounted() { var result = Method_id_397.PrimeNumberSets(15, 15); Assert.Equal(0, result); }
[Fact] public void TestPrimeSetBitsAreCounted() { var result = Method_id_397.PrimeNumberSets(31, 31); Assert.Equal(1, result); }
[Fact] public void TestCompositeSetBitsCanFailAfterMultipleDivisorChecks() { var result = Method_id_397.PrimeNumberSets(511, 511); Assert.Equal(0, result); }

    }
}
