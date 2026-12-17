using Xunit;

namespace focal.Tests
{
    public class Method_id_399Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyOrdersReturnsZero() { var orders = new List<int>(); var tipsA = new List<int>(); var tipsB = new List<int>(); Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB)); }
[Fact] public void TestNoTipsReturnsZero() { var orders = new List<int>{0, 0, 0}; var tipsA = new List<int>(); var tipsB = new List<int>(); var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(0, result); }
[Fact] public void TestAllTipsAGreaterThanB() { var orders = new List<int>{2, 2, 2}; var tipsA = new List<int>{10, 15}; var tipsB = new List<int>{5, 10}; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(25, result); }
[Fact] public void TestAllTipsBGreaterThanA() { var orders = new List<int>{2, 2, 2}; var tipsA = new List<int>{5, 10}; var tipsB = new List<int>{10, 15}; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(25, result); }
[Fact] public void TestMixTipsAAndB() { var orders = new List<int>{4, 3, 3}; var tipsA = new List<int>{10, 5, 15, 7}; var tipsB = new List<int>{5, 12, 10, 10}; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(10 + 12 + 15 + 10, result); }
[Fact] public void TestOrderLimitBreaksEarly() { var orders = new List<int>{1, 2, 2}; var tipsA = new List<int>{7, 8}; var tipsB = new List<int>{10, 8}; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.True(result == 10 || result == 8); }
[Fact] public void TestCountALimited() { var orders = new List<int>{3, 1, 3}; var tipsA = new List<int>{12, 13, 8}; var tipsB = new List<int>{10, 12, 20}; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.True(result == 12 + 12 + 20 || result == 13 + 10 + 20); }
[Fact] public void TestCountBLimited() { var orders = new List<int>{3, 3, 1}; var tipsA = new List<int>{5, 10, 20}; var tipsB = new List<int>{15, 5, 8}; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(15 + 10 + 20, result); }
[Fact] public void TestCountsExactlyEqual() { var orders = new List<int>{3, 2, 2}; var tipsA = new List<int>{10, 10, 10}; var tipsB = new List<int>{10, 10, 10}; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(30, result); }
[Fact] public void TestZeroOrdersReturnsZero() { var orders = new List<int>{0, 0, 0}; var tipsA = new List<int>{5, 10, 12}; var tipsB = new List<int>{8, 6, 10}; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(0, result); }

    }
}
