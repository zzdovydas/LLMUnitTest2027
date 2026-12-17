using Xunit;

namespace focal.Tests
{
    public class Method_id_420Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestReturnsInitialPopulationWhenMonthsIsOne() { var result = Method_id_420.MakeOutAndDie(1, 1); Assert.Equal(1m, result); }
[Fact] void TestReturnsInitialPopulationWhenMonthsIsZero() { var result = Method_id_420.MakeOutAndDie(0, 1); Assert.Equal(1m, result); }
[Fact] void TestHandlesSingleMonthLifespan() { var result = Method_id_420.MakeOutAndDie(2, 1, 5); Assert.Equal(0m, result); }
[Fact] void TestProcessesOneOlderCohort() { var result = Method_id_420.MakeOutAndDie(2, 2, 3); Assert.Equal(1m, result); }
[Fact] void TestAppliesProductionAcrossMultipleMonths() { var result = Method_id_420.MakeOutAndDie(3, 2, 2); Assert.Equal(2m, result); }
[Fact] void TestShiftsMultipleOlderCohorts() { var result = Method_id_420.MakeOutAndDie(4, 3, 2); Assert.Equal(4m, result); }
[Fact] void TestHandlesZeroProduction() { var result = Method_id_420.MakeOutAndDie(3, 2, 0); Assert.Equal(0m, result); }
[Fact] void TestThrowsForZeroSuicideTime() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_420.MakeOutAndDie(1, 0)); }
[Fact] void TestThrowsForNegativeSuicideTime() { Assert.Throws<OverflowException>(() => Method_id_420.MakeOutAndDie(1, -1)); }

    }
}
