using Xunit;

namespace focal.Tests
{
    public class Method_id_195Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEarlierYearReturnsTrue()
{
    var sut = new Method_id_195();
    var actual = sut.lessOREqual("31/12/2020", "01/01/2021");
    Assert.True(actual);
}
[Fact]
void TestLaterYearReturnsFalse()
{
    var sut = new Method_id_195();
    var actual = sut.lessOREqual("01/01/2021", "31/12/2020");
    Assert.False(actual);
}
[Fact]
void TestEarlierMonthInSameYearReturnsTrue()
{
    var sut = new Method_id_195();
    var actual = sut.lessOREqual("31/01/2021", "01/02/2021");
    Assert.True(actual);
}
[Fact]
void TestLaterMonthInSameYearReturnsFalse()
{
    var sut = new Method_id_195();
    var actual = sut.lessOREqual("01/02/2021", "31/01/2021");
    Assert.False(actual);
}
[Fact]
void TestEarlierDayInSameMonthAndYearReturnsTrue()
{
    var sut = new Method_id_195();
    var actual = sut.lessOREqual("01/02/2021", "02/02/2021");
    Assert.True(actual);
}
[Fact]
void TestEqualDayMonthAndYearReturnsTrue()
{
    var sut = new Method_id_195();
    var actual = sut.lessOREqual("02/02/2021", "02/02/2021");
    Assert.True(actual);
}
[Fact]
void TestLaterDayInSameMonthAndYearReturnsFalse()
{
    var sut = new Method_id_195();
    var actual = sut.lessOREqual("03/02/2021", "02/02/2021");
    Assert.False(actual);
}
[Fact]
void TestLeadingZerosCompareNumericalComponents()
{
    var sut = new Method_id_195();
    var actual = sut.lessOREqual("01/02/2021", "1/2/2021");
    Assert.True(actual);
}

    }
}
