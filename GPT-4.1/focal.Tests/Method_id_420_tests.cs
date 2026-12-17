using Xunit;

namespace focal.Tests
{
    public class Method_id_420Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MakeOutAndDieWithOneMonthAndSuicideTimeOneReturnsOne() {
    var result = Method_id_420.MakeOutAndDie(1, 1, 1);
    Assert.Equal(1, result);
}
[Fact] public void MakeOutAndDieWithTwoMonthsAndSuicideTimeOneProducesZero() {
    var result = Method_id_420.MakeOutAndDie(2, 1, 1);
    Assert.Equal(0, result);
}
[Fact] public void MakeOutAndDieWithThreeMonthsAndSuicideTimeTwoProducesOne() {
    var result = Method_id_420.MakeOutAndDie(3, 2, 1);
    Assert.Equal(1, result);
}
[Fact] public void MakeOutAndDieProducesWithProducingValueChangesPopulation() {
    var result = Method_id_420.MakeOutAndDie(4, 3, 2);
    Assert.True(result > 1);
}
[Fact] public void MakeOutAndDieWithMonthsEqualZeroReturnsOne() {
    var result = Method_id_420.MakeOutAndDie(0, 1, 1);
    Assert.Equal(1, result);
}
[Theory] [InlineData(1, 5, 1)] [InlineData(1, 2, 3)] [InlineData(2, 2, 1)] public void MakeOutAndDieWithVariousSingleOrShortLifespans(int months, int suicideTime, int producing) {
    var result = Method_id_420.MakeOutAndDie(months, suicideTime, producing);
    Assert.True(result >= 0);
}
[Fact] public void MakeOutAndDieWithLargeValuesCalculatesWithoutException() {
    var result = Method_id_420.MakeOutAndDie(20, 10, 4);
    Assert.True(result >= 0);
}

    }
}
