using Xunit;

namespace focal.Tests
{
    public class Method_id_194Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestLaterYearReturnsTrue() { var sut = new Method_id_194(); var result = sut.greaterOREqual("01/01/2024", "31/12/2023"); Assert.True(result); }
[Fact] void TestEarlierYearReturnsFalse() { var sut = new Method_id_194(); var result = sut.greaterOREqual("31/12/2023", "01/01/2024"); Assert.False(result); }
[Fact] void TestLaterMonthSameYearReturnsTrue() { var sut = new Method_id_194(); var result = sut.greaterOREqual("01/06/2024", "31/05/2024"); Assert.True(result); }
[Fact] void TestEarlierMonthSameYearReturnsFalse() { var sut = new Method_id_194(); var result = sut.greaterOREqual("31/05/2024", "01/06/2024"); Assert.False(result); }
[Fact] void TestLaterDaySameMonthReturnsTrue() { var sut = new Method_id_194(); var result = sut.greaterOREqual("15/06/2024", "14/06/2024"); Assert.True(result); }
[Fact] void TestEqualDayReturnsTrue() { var sut = new Method_id_194(); var result = sut.greaterOREqual("15/06/2024", "15/06/2024"); Assert.True(result); }
[Fact] void TestEarlierDaySameMonthReturnsFalse() { var sut = new Method_id_194(); var result = sut.greaterOREqual("14/06/2024", "15/06/2024"); Assert.False(result); }

    }
}
