using Xunit;

namespace focal.Tests
{
    public class Method_id_420Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestMakeOutAndDieMonthsOneReturnsOne()
{
    var result = Method_id_420.MakeOutAndDie(1, 3);
    Assert.Equal(1m, result);
}
[Fact]
public void TestMakeOutAndDieMonthsSixSuicideThreeReturnsFour()
{
    var result = Method_id_420.MakeOutAndDie(6, 3);
    Assert.Equal(4m, result);
}
[Fact]
public void TestMakeOutAndDieWithProducingTwoReturnsExpected()
{
    var result = Method_id_420.MakeOutAndDie(5, 2, 2);
    Assert.Equal(4m, result);
}
[Fact]
public void TestMakeOutAndDieSuicideTimeOneReturnsZero()
{
    var result = Method_id_420.MakeOutAndDie(3, 1);
    Assert.Equal(0m, result);
}
[Fact]
public void TestMakeOutAndDieNegativeMonthsReturnsOne()
{
    var result = Method_id_420.MakeOutAndDie(-5, 3);
    Assert.Equal(1m, result);
}
[Fact]
public void TestMakeOutAndDieSuicideTimeZeroThrowsIndexOutOfRangeException()
{
    Assert.Throws<IndexOutOfRangeException>(() => Method_id_420.MakeOutAndDie(3, 0));
}

    }
}
