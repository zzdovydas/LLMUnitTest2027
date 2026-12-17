using Xunit;

namespace focal.Tests
{
    public class Method_id_399Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyTipsReturnsZero() { var orders = new List<int> { 1, 1, 1 }; var tipsA = new List<int>(); var tipsB = new List<int>(); var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(0, result); }
[Fact] public void TestZeroOrdersBreaksImmediately() { var orders = new List<int> { 0, 1, 1 }; var tipsA = new List<int> { 5 }; var tipsB = new List<int> { 3 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(0, result); }
[Fact] public void TestTipsAGreaterChoosesA() { var orders = new List<int> { 2, 2, 2 }; var tipsA = new List<int> { 5, 6 }; var tipsB = new List<int> { 3, 4 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(11, result); }
[Fact] public void TestTipsBGreaterChoosesB() { var orders = new List<int> { 2, 2, 2 }; var tipsA = new List<int> { 1, 2 }; var tipsB = new List<int> { 3, 4 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(7, result); }
[Fact] public void TestEqualTipsChoosesA() { var orders = new List<int> { 1, 1, 1 }; var tipsA = new List<int> { 5 }; var tipsB = new List<int> { 5 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(5, result); }
[Fact] public void TestLimitAReachedSkipsRemainingOrders() { var orders = new List<int> { 3, 0, 3 }; var tipsA = new List<int> { 5, 6, 7 }; var tipsB = new List<int> { 1, 2, 3 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(5, result); }
[Fact] public void TestEqualTipsFallsToBWhenLimitAReached() { var orders = new List<int> { 2, 0, 2 }; var tipsA = new List<int> { 5, 5 }; var tipsB = new List<int> { 5, 5 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(10, result); }
[Fact] public void TestLimitBReachedSkipsRemainingOrders() { var orders = new List<int> { 3, 3, 0 }; var tipsA = new List<int> { 1, 2, 3 }; var tipsB = new List<int> { 5, 6, 7 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(5, result); }
[Fact] public void TestOrderCountLimitBreaksLoopEarly() { var orders = new List<int> { 2, 5, 5 }; var tipsA = new List<int> { 5, 6, 7 }; var tipsB = new List<int> { 1, 2, 3 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(11, result); }
[Fact] public void TestMixedTipsChoosesBothSources() { var orders = new List<int> { 3, 3, 3 }; var tipsA = new List<int> { 5, 1, 4 }; var tipsB = new List<int> { 2, 6, 4 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(15, result); }

    }
}
