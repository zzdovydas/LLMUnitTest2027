using Xunit;

namespace focal.Tests
{
    public class Method_id_420Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestMonthsZeroReturnsOne() { var result = Method_id_420.MakeOutAndDie(0, 5, 1); Assert.Equal(1m, result); }
[Fact] internal void TestMonthsOneReturnsOne() { var result = Method_id_420.MakeOutAndDie(1, 5, 1); Assert.Equal(1m, result); }
[Fact] internal void TestMonthsTwoWithDefaultProducing() { var result = Method_id_420.MakeOutAndDie(2, 5, 1); Assert.Equal(1m, result); }
[Fact] internal void TestMonthsThreeWithDefaultProducing() { var result = Method_id_420.MakeOutAndDie(3, 5, 1); Assert.Equal(2m, result); }
[Fact] internal void TestMonthsFourWithDefaultProducing() { var result = Method_id_420.MakeOutAndDie(4, 5, 1); Assert.Equal(3m, result); }
[Fact] internal void TestMonthsFiveWithDefaultProducing() { var result = Method_id_420.MakeOutAndDie(5, 5, 1); Assert.Equal(5m, result); }
[Fact] internal void TestMonthsSixWithDefaultProducing() { var result = Method_id_420.MakeOutAndDie(6, 5, 1); Assert.Equal(8m, result); }
[Fact] internal void TestMonthsSevenWithDefaultProducing() { var result = Method_id_420.MakeOutAndDie(7, 5, 1); Assert.Equal(13m, result); }
[Fact] internal void TestMonthsTenWithDefaultProducing() { var result = Method_id_420.MakeOutAndDie(10, 5, 1); Assert.Equal(55m, result); }
[Fact] internal void TestSuicideTimeOne() { var result = Method_id_420.MakeOutAndDie(5, 1, 1); Assert.Equal(1m, result); }
[Fact] internal void TestSuicideTimeTwo() { var result = Method_id_420.MakeOutAndDie(5, 2, 1); Assert.Equal(3m, result); }
[Fact] internal void TestSuicideTimeThree() { var result = Method_id_420.MakeOutAndDie(5, 3, 1); Assert.Equal(4m, result); }
[Fact] internal void TestSuicideTimeTen() { var result = Method_id_420.MakeOutAndDie(10, 10, 1); Assert.Equal(512m, result); }
[Fact] internal void TestProducingZero() { var result = Method_id_420.MakeOutAndDie(5, 3, 0); Assert.Equal(1m, result); }
[Fact] internal void TestProducingTwo() { var result = Method_id_420.MakeOutAndDie(5, 3, 2); Assert.Equal(7m, result); }
[Fact] internal void TestProducingThree() { var result = Method_id_420.MakeOutAndDie(5, 3, 3); Assert.Equal(10m, result); }
[Fact] internal void TestProducingFive() { var result = Method_id_420.MakeOutAndDie(5, 3, 5); Assert.Equal(16m, result); }
[Fact] internal void TestLargeMonthsValue() { var result = Method_id_420.MakeOutAndDie(20, 5, 1); Assert.Equal(10946m, result); }
[Fact] internal void TestCombinationLowMonthsHighSuicideTime() { var result = Method_id_420.MakeOutAndDie(3, 10, 1); Assert.Equal(2m, result); }
[Fact] internal void TestCombinationHighProducingLowSuicideTime() { var result = Method_id_420.MakeOutAndDie(6, 2, 10); Assert.Equal(101m, result); }
[Fact] internal void TestEdgeCaseMonthsEqualsSuicideTime() { var result = Method_id_420.MakeOutAndDie(5, 5, 1); Assert.Equal(5m, result); }
[Fact] internal void TestEdgeCaseMonthsLessThanSuicideTime() { var result = Method_id_420.MakeOutAndDie(3, 5, 1); Assert.Equal(2m, result); }
[Fact] internal void TestEdgeCaseMonthsGreaterThanSuicideTime() { var result = Method_id_420.MakeOutAndDie(8, 3, 1); Assert.Equal(13m, result); }

    }
}
