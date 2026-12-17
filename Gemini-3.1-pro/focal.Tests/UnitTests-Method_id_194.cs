using Xunit;

namespace focal.Tests
{
    public class Method_id_194Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestYearGreaterReturnsTrue() { var instance = new Method_id_194(); bool result = instance.greaterOREqual("01/01/2021", "01/01/2020"); Assert.True(result); }
[Fact] public void TestSameYearMonthGreaterReturnsTrue() { var instance = new Method_id_194(); bool result = instance.greaterOREqual("01/02/2020", "01/01/2020"); Assert.True(result); }
[Fact] public void TestSameYearMonthDayGreaterReturnsTrue() { var instance = new Method_id_194(); bool result = instance.greaterOREqual("02/01/2020", "01/01/2020"); Assert.True(result); }
[Fact] public void TestEqualDatesReturnsTrue() { var instance = new Method_id_194(); bool result = instance.greaterOREqual("01/01/2020", "01/01/2020"); Assert.True(result); }
[Fact] public void TestSameYearMonthDayLessReturnsFalse() { var instance = new Method_id_194(); bool result = instance.greaterOREqual("01/01/2020", "02/01/2020"); Assert.False(result); }
[Fact] public void TestSameYearMonthLessReturnsFalse() { var instance = new Method_id_194(); bool result = instance.greaterOREqual("01/01/2020", "01/02/2020"); Assert.False(result); }
[Fact] public void TestYearLessReturnsFalse() { var instance = new Method_id_194(); bool result = instance.greaterOREqual("01/01/2020", "01/01/2021"); Assert.False(result); }

    }
}
