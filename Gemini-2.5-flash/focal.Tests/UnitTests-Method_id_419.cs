using Xunit;

namespace focal.Tests
{
    public class Method_id_419Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMonthsZeroReturnsOne() { Decimal expected = 1M; Decimal result = Method_id_419.MakeOut(0, 5); Assert.Equal(expected, result); }
[Fact] public void TestMonthsOneReturnsOne() { Decimal expected = 1M; Decimal result = Method_id_419.MakeOut(1, 10); Assert.Equal(expected, result); }
[Fact] public void TestProducingZeroReturnsOneForMonthsGreaterThanOne() { Decimal expected = 1M; Decimal result = Method_id_419.MakeOut(5, 0); Assert.Equal(expected, result); }
[Theory] [InlineData(2, 1, 1)] [InlineData(3, 1, 2)] [InlineData(4, 1, 3)] [InlineData(5, 1, 5)] [InlineData(6, 1, 8)] public void TestProducingOneReturnsFibonacci(int months, int producing, Decimal expected) { Decimal result = Method_id_419.MakeOut(months, producing); Assert.Equal(expected, result); }
[Fact] public void TestMonthsTwoProducingPositive() { Decimal expected = 1M; Decimal result = Method_id_419.MakeOut(2, 5); Assert.Equal(expected, result); }
[Fact] public void TestMonthsThreeProducingPositive() { Decimal expected = 6M; Decimal result = Method_id_419.MakeOut(3, 5); Assert.Equal(expected, result); }
[Fact] public void TestMonthsFourProducingTwo() { Decimal expected = 5M; Decimal result = Method_id_419.MakeOut(4, 2); Assert.Equal(expected, result); }
[Fact] public void TestMonthsSixProducingTwo() { Decimal expected = 21M; Decimal result = Method_id_419.MakeOut(6, 2); Assert.Equal(expected, result); }
[Fact] public void TestMonthsFourProducingNegativeOne() { Decimal expected = -1M; Decimal result = Method_id_419.MakeOut(4, -1); Assert.Equal(expected, result); }
[Fact] public void TestMonthsFiveProducingNegativeTwo() { Decimal expected = -1M; Decimal result = Method_id_419.MakeOut(5, -2); Assert.Equal(expected, result); }

    }
}
