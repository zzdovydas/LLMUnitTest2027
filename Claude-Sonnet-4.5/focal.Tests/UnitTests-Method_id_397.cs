using Xunit;

namespace focal.Tests
{
    public class Method_id_397Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleNumberWithOneBitReturnsZero() { int result = Method_id_397.PrimeNumberSets(1, 1); Assert.Equal(0, result); }
[Fact] internal void TestSingleNumberWithTwoBitsReturnsOne() { int result = Method_id_397.PrimeNumberSets(3, 3); Assert.Equal(1, result); }
[Fact] internal void TestSingleNumberWithThreeBitsReturnsOne() { int result = Method_id_397.PrimeNumberSets(7, 7); Assert.Equal(1, result); }
[Fact] internal void TestRangeWithAllOneBitNumbers() { int result = Method_id_397.PrimeNumberSets(1, 2); Assert.Equal(0, result); }
[Fact] internal void TestRangeWithMixedBitCounts() { int result = Method_id_397.PrimeNumberSets(1, 7); Assert.Equal(4, result); }
[Fact] internal void TestRangeWithCompositeBitCount() { int result = Method_id_397.PrimeNumberSets(15, 15); Assert.Equal(0, result); }
[Fact] internal void TestRangeWithPrimeBitCountFive() { int result = Method_id_397.PrimeNumberSets(31, 31); Assert.Equal(1, result); }
[Fact] internal void TestRangeWithPrimeBitCountSeven() { int result = Method_id_397.PrimeNumberSets(127, 127); Assert.Equal(1, result); }
[Fact] internal void TestLargeRangeWithVariousBitCounts() { int result = Method_id_397.PrimeNumberSets(1, 15); Assert.Equal(7, result); }
[Fact] internal void TestBoundaryConditionLEqualsR() { int result = Method_id_397.PrimeNumberSets(5, 5); Assert.Equal(1, result); }
[Fact] internal void TestNumberWithFourBitsComposite() { int result = Method_id_397.PrimeNumberSets(15, 15); Assert.Equal(0, result); }
[Fact] internal void TestRangeWithMultipleCompositeBitCounts() { int result = Method_id_397.PrimeNumberSets(63, 63); Assert.Equal(0, result); }
[Fact] internal void TestRangeFromOneToThirtyOne() { int result = Method_id_397.PrimeNumberSets(1, 31); Assert.Equal(11, result); }
[Fact] internal void TestZeroToZeroRange() { int result = Method_id_397.PrimeNumberSets(0, 0); Assert.Equal(0, result); }
[Fact] internal void TestRangeWithPrimeBitCountEleven() { int result = Method_id_397.PrimeNumberSets(2047, 2047); Assert.Equal(1, result); }
[Fact] internal void TestRangeWithNineBitsComposite() { int result = Method_id_397.PrimeNumberSets(511, 511); Assert.Equal(0, result); }
[Fact] internal void TestSmallRangeWithTwoAndThree() { int result = Method_id_397.PrimeNumberSets(3, 7); Assert.Equal(2, result); }
[Fact] internal void TestRangeWithSixBitsComposite() { int result = Method_id_397.PrimeNumberSets(63, 63); Assert.Equal(0, result); }
[Fact] internal void TestRangeWithEightBitsComposite() { int result = Method_id_397.PrimeNumberSets(255, 255); Assert.Equal(0, result); }

    }
}
