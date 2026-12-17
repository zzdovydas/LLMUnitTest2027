using Xunit;

namespace focal.Tests
{
    public class Method_id_420Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMonthsOneReturnsOne() { Decimal result = Method_id_420.MakeOutAndDie(1, 3); Assert.Equal(1m, result); }
[Fact] public void TestMonthsZeroReturnsOne() { Decimal result = Method_id_420.MakeOutAndDie(0, 3); Assert.Equal(1m, result); }
[Fact] public void TestMonthsTwoSuicideTimeThreeReturnsOne() { Decimal result = Method_id_420.MakeOutAndDie(2, 3); Assert.Equal(1m, result); }
[Fact] public void TestMonthsThreeSuicideTimeThreeReturnsTwo() { Decimal result = Method_id_420.MakeOutAndDie(3, 3); Assert.Equal(2m, result); }
[Fact] public void TestMonthsFiveSuicideTimeThreeReturnsThree() { Decimal result = Method_id_420.MakeOutAndDie(5, 3); Assert.Equal(3m, result); }
[Fact] public void TestSuicideTimeOneReturnsZero() { Decimal result = Method_id_420.MakeOutAndDie(3, 1); Assert.Equal(0m, result); }
[Fact] public void TestProducingTwoMonthsThreeReturnsThree() { Decimal result = Method_id_420.MakeOutAndDie(3, 3, 2); Assert.Equal(3m, result); }
[Fact] public void TestProducingTwoMonthsFourReturnsFour() { Decimal result = Method_id_420.MakeOutAndDie(4, 3, 2); Assert.Equal(4m, result); }
[Fact] public void TestSuicideTimeZeroThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_420.MakeOutAndDie(3, 0)); }

    }
}
