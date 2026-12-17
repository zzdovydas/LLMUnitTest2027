using Xunit;

namespace focal.Tests
{
    public class Method_id_399Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void TestEmptyInputReturnsZero(){List<int> orders = new List<int>{0, 0, 0};List<int> tipsA = new List<int>();List<int> tipsB = new List<int>();int result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);Assert.Equal(0, result);}
[Fact]public void TestOrdersLimitReachedEarlyReturnsCorrectSum(){List<int> orders = new List<int>{1, 5, 5};List<int> tipsA = new List<int>{10, 20};List<int> tipsB = new List<int>{5, 15};int result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);Assert.Equal(10, result);}
[Fact]public void TestOnlyATipsChosenReturnsCorrectSum(){List<int> orders = new List<int>{3, 3, 3};List<int> tipsA = new List<int>{10, 20, 30};List<int> tipsB = new List<int>{5, 15, 25};int result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);Assert.Equal(60, result);}
[Fact]public void TestOnlyBTipsChosenReturnsCorrectSum(){List<int> orders = new List<int>{3, 3, 3};List<int> tipsA = new List<int>{5, 15, 25};List<int> tipsB = new List<int>{10, 20, 30};int result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);Assert.Equal(60, result);}
[Fact]public void TestTieBreakingPicksAReturnsCorrectSum(){List<int> orders = new List<int>{1, 1, 1};List<int> tipsA = new List<int>{10};List<int> tipsB = new List<int>{10};int result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);Assert.Equal(10, result);}
[Fact]public void TestMixedTipsCorrectlySummed(){List<int> orders = new List<int>{4, 4, 4};List<int> tipsA = new List<int>{10, 5, 20, 15};List<int> tipsB = new List<int>{8, 12, 18, 25};int result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);Assert.Equal(67, result);}
[Fact]public void TestNeitherTipChosenForIndexIfLimitsAndConditionsFail(){List<int> orders = new List<int>{2, 0, 0};List<int> tipsA = new List<int>{10, 20, 30};List<int> tipsB = new List<int>{5, 15, 25};int result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);Assert.Equal(10, result);}
[Fact]public void TestCountBLimitReachedReturnsCorrectSum(){List<int> orders = new List<int>{2, 5, 1};List<int> tipsA = new List<int>{5, 15, 25};List<int> tipsB = new List<int>{10, 20, 30};int result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);Assert.Equal(30, result);}
[Fact]public void TestOrdersListTooSmallThrowsArgumentOutOfRangeException(){List<int> orders = new List<int>{10, 5};List<int> tipsA = new List<int>{1, 2, 3};List<int> tipsB = new List<int>{4, 5, 6};Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB));}
[Fact]public void TestNegativeOrdersLimitsReturnsZero(){List<int> orders = new List<int>{3, -1, -1};List<int> tipsA = new List<int>{10, 20, 30};List<int> tipsB = new List<int>{5, 15, 25};int result = Method_id_399.MaximumTipCalculator(orders, tipsA, tipsB);Assert.Equal(0, result);}

    }
}
