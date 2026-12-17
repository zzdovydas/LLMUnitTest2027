using Xunit;

namespace focal.Tests
{
    public class Method_id_399Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MaximumTipCalculatorBreakConditionReturnsCorrectSum() { var orders = new List<int> { 1, 5, 5 }; var tipsA = new List<int> { 10, 20 }; var tipsB = new List<int> { 5, 5 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(10, result); }
[Fact] public void MaximumTipCalculatorNormalExecutionReturnsCorrectSum() { var orders = new List<int> { 5, 5, 5 }; var tipsA = new List<int> { 10, 5 }; var tipsB = new List<int> { 5, 10 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(20, result); }
[Fact] public void MaximumTipCalculatorExceedsCountASkipsItem() { var orders = new List<int> { 5, 0, 5 }; var tipsA = new List<int> { 10, 10 }; var tipsB = new List<int> { 5, 5 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(10, result); }
[Fact] public void MaximumTipCalculatorExceedsCountBSkipsItem() { var orders = new List<int> { 5, 5, 0 }; var tipsA = new List<int> { 5, 5 }; var tipsB = new List<int> { 10, 10 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(10, result); }
[Fact] public void MaximumTipCalculatorEqualTipsExceedsCountAUsesCountB() { var orders = new List<int> { 5, 0, 5 }; var tipsA = new List<int> { 10, 10 }; var tipsB = new List<int> { 5, 10 }; var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(20, result); }
[Fact] public void MaximumTipCalculatorEmptyTipsReturnsZero() { var orders = new List<int> { 5, 5, 5 }; var tipsA = new List<int>(); var tipsB = new List<int>(); var result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB); Assert.Equal(0, result); }

    }
}
