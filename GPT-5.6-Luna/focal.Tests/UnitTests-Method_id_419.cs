using Xunit;

namespace focal.Tests
{
    public class Method_id_419Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestMinimumMonthsReturnsInitialValue()
{
    var months = int.MinValue;
    var producing = 5;
    var actual = Method_id_419.MakeOut(months, producing);
    Assert.Equal(1m, actual);
}
[Fact]
void TestZeroMonthsReturnsInitialValue()
{
    var months = 0;
    var producing = 5;
    var actual = Method_id_419.MakeOut(months, producing);
    Assert.Equal(1m, actual);
}
[Fact]
void TestOneMonthReturnsInitialValue()
{
    var months = 1;
    var producing = 5;
    var actual = Method_id_419.MakeOut(months, producing);
    Assert.Equal(1m, actual);
}
[Fact]
void TestTwoMonthsExecutesLoopOnce()
{
    var months = 2;
    var producing = 7;
    var actual = Method_id_419.MakeOut(months, producing);
    Assert.Equal(1m, actual);
}
[Fact]
void TestRepeatedIterationsWithUnitProductionReturnFibonacciValue()
{
    var months = 5;
    var producing = 1;
    var actual = Method_id_419.MakeOut(months, producing);
    Assert.Equal(5m, actual);
}
[Fact]
void TestZeroProductionPreservesInitialValue()
{
    var months = 6;
    var producing = 0;
    var actual = Method_id_419.MakeOut(months, producing);
    Assert.Equal(1m, actual);
}
[Fact]
void TestNegativeProductionReturnsNegativeResult()
{
    var months = 4;
    var producing = -2;
    var actual = Method_id_419.MakeOut(months, producing);
    Assert.Equal(-3m, actual);
}
[Fact]
void TestMaximumProductionWithFewMonthsUsesDecimalArithmetic()
{
    var months = 3;
    var producing = int.MaxValue;
    var actual = Method_id_419.MakeOut(months, producing);
    Assert.Equal(2147483648m, actual);
}
[Fact]
void TestDecimalOverflowIsPropagated()
{
    var months = 9;
    var producing = int.MaxValue;
    var exception = Assert.Throws<System.OverflowException>(() => Method_id_419.MakeOut(months, producing));
    Assert.NotNull(exception);
}

    }
}
