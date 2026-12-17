using Xunit;

namespace focal.Tests
{
    public class Method_id_420Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMonthsZeroReturnsOne() { Decimal expected = 1; Decimal actual = Method_id_420.MakeOutAndDie(0, 1, 1); Assert.Equal(expected, actual); }
[Fact] public void TestMonthsOneReturnsOne() { Decimal expected = 1; Decimal actual = Method_id_420.MakeOutAndDie(1, 1, 1); Assert.Equal(expected, actual); }
[Fact] public void TestSuicideTimeZeroThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_420.MakeOutAndDie(1, 0, 1)); }
[Fact] public void TestNegativeSuicideTimeThrowsOverflowException() { Assert.Throws<OverflowException>(() => Method_id_420.MakeOutAndDie(1, -1, 1)); }
[Fact] public void TestMonthsTwoSuicideTimeOneProducingOne() { Decimal expected = 0; Decimal actual = Method_id_420.MakeOutAndDie(2, 1, 1); Assert.Equal(expected, actual); }
[Fact] public void TestMonthsFiveSuicideTimeTwoProducingOne() { Decimal expected = 1; Decimal actual = Method_id_420.MakeOutAndDie(5, 2, 1); Assert.Equal(expected, actual); }
[Fact] public void TestMonthsThreeSuicideTimeTwoProducingZero() { Decimal expected = 0; Decimal actual = Method_id_420.MakeOutAndDie(3, 2, 0); Assert.Equal(expected, actual); }
[Fact] public void TestMonthsThreeSuicideTimeTwoProducingNegativeOne() { Decimal expected = -1; Decimal actual = Method_id_420.MakeOutAndDie(3, 2, -1); Assert.Equal(expected, actual); }
[Fact] public void TestMonthsTenSuicideTimeThreeProducingOne() { Decimal expected = 12; Decimal actual = Method_id_420.MakeOutAndDie(10, 3, 1); Assert.Equal(expected, actual); }
[Fact] public void TestMonthsLargeSuicideTimeOneProducingOne() { Decimal expected = 0; Decimal actual = Method_id_420.MakeOutAndDie(100, 1, 1); Assert.Equal(expected, actual); }
[Fact] public void TestMonthsThreeSuicideTimeThreeProducingOne() { Decimal expected = 2; Decimal actual = Method_id_420.MakeOutAndDie(3, 3, 1); Assert.Equal(expected, actual); }

    }
}
