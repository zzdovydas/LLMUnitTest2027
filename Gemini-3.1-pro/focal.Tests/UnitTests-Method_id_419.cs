using Xunit;

namespace focal.Tests
{
    public class Method_id_419Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMakeOutZeroMonthsReturnsOne() { int months = 0; int producing = 5; decimal expected = 1m; decimal actual = Method_id_419.MakeOut(months, producing); Assert.Equal(expected, actual); }
[Fact] public void TestMakeOutOneMonthReturnsOne() { int months = 1; int producing = 5; decimal expected = 1m; decimal actual = Method_id_419.MakeOut(months, producing); Assert.Equal(expected, actual); }
[Fact] public void TestMakeOutTwoMonthsReturnsOne() { int months = 2; int producing = 3; decimal expected = 1m; decimal actual = Method_id_419.MakeOut(months, producing); Assert.Equal(expected, actual); }
[Fact] public void TestMakeOutThreeMonthsReturnsFour() { int months = 3; int producing = 3; decimal expected = 4m; decimal actual = Method_id_419.MakeOut(months, producing); Assert.Equal(expected, actual); }
[Fact] public void TestMakeOutFiveMonthsReturnsNineteen() { int months = 5; int producing = 3; decimal expected = 19m; decimal actual = Method_id_419.MakeOut(months, producing); Assert.Equal(expected, actual); }
[Fact] public void TestMakeOutNegativeMonthsReturnsOne() { int months = -5; int producing = 10; decimal expected = 1m; decimal actual = Method_id_419.MakeOut(months, producing); Assert.Equal(expected, actual); }
[Fact] public void TestMakeOutProducingZeroReturnsOne() { int months = 10; int producing = 0; decimal expected = 1m; decimal actual = Method_id_419.MakeOut(months, producing); Assert.Equal(expected, actual); }
[Fact] public void TestMakeOutProducingOneReturnsFibonacci() { int months = 5; int producing = 1; decimal expected = 5m; decimal actual = Method_id_419.MakeOut(months, producing); Assert.Equal(expected, actual); }

    }
}
