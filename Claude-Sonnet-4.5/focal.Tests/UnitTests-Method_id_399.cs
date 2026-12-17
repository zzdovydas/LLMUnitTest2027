using Xunit;

namespace focal.Tests
{
    public class Method_id_399Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBasicCaseWithEqualCounts() { var orders = new List<int> { 3, 2, 2 }; var tipsA = new List<int> { 1, 2, 3 }; var tipsB = new List<int> { 3, 2, 1 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(7, result); }
[Fact] public void TestAllOrdersFromA() { var orders = new List<int> { 3, 3, 0 }; var tipsA = new List<int> { 5, 4, 3 }; var tipsB = new List<int> { 1, 2, 3 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(12, result); }
[Fact] public void TestAllOrdersFromB() { var orders = new List<int> { 3, 0, 3 }; var tipsA = new List<int> { 1, 2, 3 }; var tipsB = new List<int> { 5, 4, 6 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(15, result); }
[Fact] public void TestCountAExceedsLimit() { var orders = new List<int> { 5, 2, 5 }; var tipsA = new List<int> { 10, 10, 10, 10, 10 }; var tipsB = new List<int> { 5, 5, 5, 5, 5 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(35, result); }
[Fact] public void TestCountBExceedsLimit() { var orders = new List<int> { 5, 5, 2 }; var tipsA = new List<int> { 5, 5, 5, 5, 5 }; var tipsB = new List<int> { 10, 10, 10, 10, 10 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(35, result); }
[Fact] public void TestBreakWhenCountOrdersReachesLimit() { var orders = new List<int> { 2, 5, 5 }; var tipsA = new List<int> { 10, 10, 10, 10 }; var tipsB = new List<int> { 5, 5, 5, 5 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(20, result); }
[Fact] public void TestEmptyLists() { var orders = new List<int> { 0, 0, 0 }; var tipsA = new List<int> { }; var tipsB = new List<int> { }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(0, result); }
[Fact] public void TestSingleOrder() { var orders = new List<int> { 1, 1, 1 }; var tipsA = new List<int> { 10 }; var tipsB = new List<int> { 5 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(10, result); }
[Fact] public void TestEqualTipsPrefersA() { var orders = new List<int> { 2, 2, 2 }; var tipsA = new List<int> { 5, 5 }; var tipsB = new List<int> { 5, 5 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(10, result); }
[Fact] public void TestCountAAtLimitSkipsA() { var orders = new List<int> { 3, 1, 3 }; var tipsA = new List<int> { 10, 5, 8 }; var tipsB = new List<int> { 5, 10, 12 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(32, result); }
[Fact] public void TestCountBAtLimitSkipsB() { var orders = new List<int> { 3, 3, 1 }; var tipsA = new List<int> { 5, 10, 8 }; var tipsB = new List<int> { 10, 5, 12 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(28, result); }
[Fact] public void TestNoContinuePathTaken() { var orders = new List<int> { 2, 1, 1 }; var tipsA = new List<int> { 5, 3 }; var tipsB = new List<int> { 10, 8 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(15, result); }
[Fact] public void TestMixedConditions() { var orders = new List<int> { 4, 2, 2 }; var tipsA = new List<int> { 10, 5, 8, 3, 7 }; var tipsB = new List<int> { 5, 10, 6, 9, 2 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(33, result); }
[Fact] public void TestZeroMaxOrders() { var orders = new List<int> { 0, 5, 5 }; var tipsA = new List<int> { 10, 10, 10 }; var tipsB = new List<int> { 5, 5, 5 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(0, result); }

    }
}
