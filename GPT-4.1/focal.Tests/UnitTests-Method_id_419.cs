using Xunit;

namespace focal.Tests
{
    public class Method_id_419Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MakeOutMonthsOneReturnsOne() { var result = Method_id_419.MakeOut(1, 10); Assert.Equal(1m, result); }
[Fact] public void MakeOutMonthsTwoWithZeroProducingReturnsOne() { var result = Method_id_419.MakeOut(2, 0); Assert.Equal(1m, result); }
[Fact] public void MakeOutMonthsThreeWithZeroProducingReturnsOne() { var result = Method_id_419.MakeOut(3, 0); Assert.Equal(1m, result); }
[Fact] public void MakeOutMonthsThreeWithOneProducingReturnsTwo() { var result = Method_id_419.MakeOut(3, 1); Assert.Equal(2m, result); }
[Fact] public void MakeOutMonthsFiveWithTwoProducingReturnsFive() { var result = Method_id_419.MakeOut(5, 2); Assert.Equal(5m, result); }
[Fact] public void MakeOutMonthsZeroReturnsZero() { var result = Method_id_419.MakeOut(0, 1); Assert.Equal(0m, result); }
[Fact] public void MakeOutWithNegativeProducingReturnsExpected() { var result = Method_id_419.MakeOut(4, -3); Assert.Equal(1m, result); }

    }
}
