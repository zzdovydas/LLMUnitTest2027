using Xunit;

namespace focal.Tests
{
    public class Method_id_397Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSetBitsCountIsZeroReturnsOne() { int l = 0; int r = 0; int result = Method_id_397.PrimeNumberSets(l, r); Assert.Equal(1, result); }
[Fact] public void TestSetBitsCountIsOneReturnsZero() { int l = 1; int r = 1; int result = Method_id_397.PrimeNumberSets(l, r); Assert.Equal(0, result); }
[Fact] public void TestSetBitsCountIsTwoReturnsOne() { int l = 3; int r = 3; int result = Method_id_397.PrimeNumberSets(l, r); Assert.Equal(1, result); }
[Fact] public void TestSetBitsCountIsThreeReturnsOne() { int l = 7; int r = 7; int result = Method_id_397.PrimeNumberSets(l, r); Assert.Equal(1, result); }
[Fact] public void TestSetBitsCountIsCompositeReturnsZero() { int l = 15; int r = 15; int result = Method_id_397.PrimeNumberSets(l, r); Assert.Equal(0, result); }
[Fact] public void TestSetBitsCountIsPrimeGreaterThanThreeReturnsOne() { int l = 31; int r = 31; int result = Method_id_397.PrimeNumberSets(l, r); Assert.Equal(1, result); }
[Fact] public void TestSetBitsCountIsNineReturnsZero() { int l = 511; int r = 511; int result = Method_id_397.PrimeNumberSets(l, r); Assert.Equal(0, result); }
[Fact] public void TestRangeWithMultipleValuesReturnsCorrectCount() { int l = 6; int r = 10; int result = Method_id_397.PrimeNumberSets(l, r); Assert.Equal(4, result); }
[Fact] public void TestNegativeRangeReturnsCorrectCount() { int l = -2; int r = -1; int result = Method_id_397.PrimeNumberSets(l, r); Assert.Equal(1, result); }
[Fact] public void TestLeftGreaterThanRightReturnsZero() { int l = 5; int r = 4; int result = Method_id_397.PrimeNumberSets(l, r); Assert.Equal(0, result); }

    }
}
