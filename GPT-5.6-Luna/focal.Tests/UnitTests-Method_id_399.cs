using Xunit;

namespace focal.Tests
{
    public class Method_id_399Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyTipListsReturnZero()
{
    var orders = new System.Collections.Generic.List<int> { 3, 1, 1 };
    var tipsA = new System.Collections.Generic.List<int>();
    var tipsB = new System.Collections.Generic.List<int>();

    var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);

    Assert.Equal(0, result);
}
[Fact]
void TestEqualTipsAreAssignedToA()
{
    var orders = new System.Collections.Generic.List<int> { 1, 0, 0 };
    var tipsA = new System.Collections.Generic.List<int> { 5 };
    var tipsB = new System.Collections.Generic.List<int> { 5 };

    var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);

    Assert.Equal(5, result);
}
[Fact]
void TestLowerTipAUsesTipB()
{
    var orders = new System.Collections.Generic.List<int> { 1, 0, 0 };
    var tipsA = new System.Collections.Generic.List<int> { 4 };
    var tipsB = new System.Collections.Generic.List<int> { 9 };

    var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);

    Assert.Equal(9, result);
}
[Fact]
void TestCapacityLimitsCauseSelectionsToBeSkipped()
{
    var orders = new System.Collections.Generic.List<int> { 4, 0, 0 };
    var tipsA = new System.Collections.Generic.List<int> { 8, 7, 2, 1 };
    var tipsB = new System.Collections.Generic.List<int> { 3, 6, 9, 10 };

    var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);

    Assert.Equal(17, result);
}
[Fact]
void TestZeroOrderLimitReturnsZero()
{
    var orders = new System.Collections.Generic.List<int> { 0, 0, 0 };
    var tipsA = new System.Collections.Generic.List<int> { 100 };
    var tipsB = new System.Collections.Generic.List<int> { 1 };

    var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);

    Assert.Equal(0, result);
}
[Fact]
void TestOrderLimitStopsAfterAcceptedOrders()
{
    var orders = new System.Collections.Generic.List<int> { 1, 0, 0 };
    var tipsA = new System.Collections.Generic.List<int> { 10, 2 };
    var tipsB = new System.Collections.Generic.List<int> { 5, 8 };

    var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);

    Assert.Equal(10, result);
}

    }
}
