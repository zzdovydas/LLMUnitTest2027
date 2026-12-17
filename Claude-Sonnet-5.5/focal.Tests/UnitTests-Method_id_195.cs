using Xunit;

namespace focal.Tests
{
    public class Method_id_195Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestYearLessReturnsTrue() { var obj = new Method_id_195(); var result = obj.lessOREqual("15/06/2019", "10/01/2020"); Assert.True(result); }
[Fact] public void TestYearGreaterReturnsFalse() { var obj = new Method_id_195(); var result = obj.lessOREqual("01/01/2021", "31/12/2020"); Assert.False(result); }
[Fact] public void TestSameYearMonthLessReturnsTrue() { var obj = new Method_id_195(); var result = obj.lessOREqual("25/02/2020", "01/03/2020"); Assert.True(result); }
[Fact] public void TestSameYearMonthGreaterReturnsFalse() { var obj = new Method_id_195(); var result = obj.lessOREqual("01/05/2020", "30/04/2020"); Assert.False(result); }
[Fact] public void TestSameYearMonthDayLessReturnsTrue() { var obj = new Method_id_195(); var result = obj.lessOREqual("05/03/2020", "10/03/2020"); Assert.True(result); }
[Fact] public void TestSameDateReturnsTrue() { var obj = new Method_id_195(); var result = obj.lessOREqual("10/03/2020", "10/03/2020"); Assert.True(result); }
[Fact] public void TestSameYearMonthDayGreaterReturnsFalse() { var obj = new Method_id_195(); var result = obj.lessOREqual("11/03/2020", "10/03/2020"); Assert.False(result); }

    }
}
