using Xunit;

namespace focal.Tests
{
    public class Method_id_419Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroMonthsReturnsOne() { int months = 0; int producing = 2; Decimal result = Method_id_419.MakeOut(months, producing); Assert.Equal(1m, result); }
[Fact] public void TestNegativeMonthsReturnsOne() { int months = -5; int producing = 3; Decimal result = Method_id_419.MakeOut(months, producing); Assert.Equal(1m, result); }
[Fact] public void TestOneMonthReturnsOne() { int months = 1; int producing = 5; Decimal result = Method_id_419.MakeOut(months, producing); Assert.Equal(1m, result); }
[Fact] public void TestTwoMonthsReturnsOne() { int months = 2; int producing = 5; Decimal result = Method_id_419.MakeOut(months, producing); Assert.Equal(1m, result); }
[Fact] public void TestThreeMonthsProducingTwoReturnsThree() { int months = 3; int producing = 2; Decimal result = Method_id_419.MakeOut(months, producing); Assert.Equal(3m, result); }
[Theory] [InlineData(4, 2, 5)] [InlineData(5, 2, 11)] [InlineData(6, 2, 21)] public void TestMultipleMonthsProducingTwo(int months, int producing, int expected) { Decimal result = Method_id_419.MakeOut(months, producing); Assert.Equal((Decimal)expected, result); }
[Theory] [InlineData(1, 1)] [InlineData(2, 1)] [InlineData(3, 2)] [InlineData(4, 3)] [InlineData(5, 5)] [InlineData(6, 8)] public void TestProducingOneFollowsFibonacci(int months, int expected) { int producing = 1; Decimal result = Method_id_419.MakeOut(months, producing); Assert.Equal((Decimal)expected, result); }
[Theory] [InlineData(3)] [InlineData(5)] [InlineData(10)] public void TestZeroProducingAlwaysReturnsOne(int months) { int producing = 0; Decimal result = Method_id_419.MakeOut(months, producing); Assert.Equal(1m, result); }

    }
}
