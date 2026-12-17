using Xunit;

namespace focal.Tests
{
    public class Method_id_397Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyRangeReturnsZero() { int L = 10; int R = 5; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(0, result); }
[Fact] public void TestSingleNumberWithZeroSetBitsReturnsOne() { int L = 0; int R = 0; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(1, result); }
[Fact] public void TestSingleNumberWithOneSetBitReturnsZero() { int L = 1; int R = 1; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(0, result); }
[Fact] public void TestSingleNumberWithTwoSetBitsReturnsOne() { int L = 3; int R = 3; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(1, result); }
[Fact] public void TestSingleNumberWithThreeSetBitsReturnsOne() { int L = 7; int R = 7; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(1, result); }
[Fact] public void TestSingleNumberWithPrimeSetBitsGreaterThanThreeReturnsOne() { int L = 31; int R = 31; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(1, result); }
[Fact] public void TestSingleNumberWithNonPrimeSetBitsReturnsZero() { int L = 15; int R = 15; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(0, result); }
[Fact] public void TestRangeWithMixedNumbersReturnsCorrectCount() { int L = 1; int R = 10; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(6, result); }
[Fact] public void TestRangeContainingOnlyNumbersWithOneSetBitReturnsZero() { int L = 1; int R = 2; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(0, result); }
[Fact] public void TestRangeIncludingNumbersWithSetBitsGreaterThanThreeBothPrimeAndNonPrime() { int L = 30; int R = 32; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(1, result); }
[Fact] public void TestMidRangeWithVariousSetBitCounts() { int L = 20; int R = 25; int result = Methodid397.PrimeNumberSets(L, R); Assert.Equal(5, result); }

    }
}
