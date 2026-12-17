using Xunit;

namespace focal.Tests
{
    public class Method_id_419Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestMonthsZeroReturnsOne() { decimal result = Method_id_419.MakeOut(0, 5); Assert.Equal(1m, result); }
[Fact] internal void TestMonthsOneReturnsOne() { decimal result = Method_id_419.MakeOut(1, 5); Assert.Equal(1m, result); }
[Fact] internal void TestMonthsTwoWithProducingFive() { decimal result = Method_id_419.MakeOut(2, 5); Assert.Equal(1m, result); }
[Fact] internal void TestMonthsThreeWithProducingFive() { decimal result = Method_id_419.MakeOut(3, 5); Assert.Equal(6m, result); }
[Fact] internal void TestMonthsFourWithProducingFive() { decimal result = Method_id_419.MakeOut(4, 5); Assert.Equal(11m, result); }
[Fact] internal void TestMonthsFiveWithProducingFive() { decimal result = Method_id_419.MakeOut(5, 5); Assert.Equal(66m, result); }
[Fact] internal void TestMonthsTwoWithProducingZero() { decimal result = Method_id_419.MakeOut(2, 0); Assert.Equal(1m, result); }
[Fact] internal void TestMonthsThreeWithProducingZero() { decimal result = Method_id_419.MakeOut(3, 0); Assert.Equal(1m, result); }
[Fact] internal void TestMonthsTwoWithProducingOne() { decimal result = Method_id_419.MakeOut(2, 1); Assert.Equal(1m, result); }
[Fact] internal void TestMonthsThreeWithProducingOne() { decimal result = Method_id_419.MakeOut(3, 1); Assert.Equal(2m, result); }
[Fact] internal void TestMonthsFourWithProducingOne() { decimal result = Method_id_419.MakeOut(4, 1); Assert.Equal(3m, result); }
[Fact] internal void TestMonthsTwoWithProducingTwo() { decimal result = Method_id_419.MakeOut(2, 2); Assert.Equal(1m, result); }
[Fact] internal void TestMonthsThreeWithProducingTwo() { decimal result = Method_id_419.MakeOut(3, 2); Assert.Equal(3m, result); }
[Fact] internal void TestMonthsFourWithProducingTwo() { decimal result = Method_id_419.MakeOut(4, 2); Assert.Equal(5m, result); }
[Fact] internal void TestNegativeMonthsReturnsOne() { decimal result = Method_id_419.MakeOut(-5, 5); Assert.Equal(1m, result); }
[Fact] internal void TestNegativeProducing() { decimal result = Method_id_419.MakeOut(3, -2); Assert.Equal(-1m, result); }
[Fact] internal void TestLargeMonthsValue() { decimal result = Method_id_419.MakeOut(10, 2); Assert.Equal(683m, result); }
[Fact] internal void TestLargeProducingValue() { decimal result = Method_id_419.MakeOut(5, 100); Assert.Equal(10101m, result); }

    }
}
