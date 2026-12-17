using Xunit;

namespace focal.Tests
{
    public class Method_id_397Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleBitNumberReturnsZero() { int result = Method_id_397.PrimeNumberSets(1, 1); Assert.Equal(0, result); }
[Fact] public void TestTwoSetBitsCountsAsPrime() { int result = Method_id_397.PrimeNumberSets(3, 3); Assert.Equal(1, result); }
[Fact] public void TestThreeSetBitsCountsAsPrime() { int result = Method_id_397.PrimeNumberSets(7, 7); Assert.Equal(1, result); }
[Fact] public void TestFourSetBitsIsNotPrime() { int result = Method_id_397.PrimeNumberSets(15, 15); Assert.Equal(0, result); }
[Fact] public void TestFiveSetBitsIsPrime() { int result = Method_id_397.PrimeNumberSets(31, 31); Assert.Equal(1, result); }
[Fact] public void TestSevenSetBitsIsPrime() { int result = Method_id_397.PrimeNumberSets(127, 127); Assert.Equal(1, result); }
[Fact] public void TestNineSetBitsIsNotPrime() { int result = Method_id_397.PrimeNumberSets(511, 511); Assert.Equal(0, result); }
[Fact] public void TestZeroSetBitsFallsThroughAsPrime() { int result = Method_id_397.PrimeNumberSets(0, 0); Assert.Equal(1, result); }
[Fact] public void TestRangeSixToTen() { int result = Method_id_397.PrimeNumberSets(6, 10); Assert.Equal(4, result); }
[Fact] public void TestRangeTenToFifteen() { int result = Method_id_397.PrimeNumberSets(10, 15); Assert.Equal(5, result); }
[Fact] public void TestRangeOneToTwenty() { int result = Method_id_397.PrimeNumberSets(1, 20); Assert.Equal(14, result); }
[Fact] public void TestLeftGreaterThanRightReturnsZero() { int result = Method_id_397.PrimeNumberSets(10, 5); Assert.Equal(0, result); }
[Fact] public void TestNegativeNumberHasThirtyTwoSetBitsNotPrime() { int result = Method_id_397.PrimeNumberSets(-1, -1); Assert.Equal(0, result); }

    }
}
