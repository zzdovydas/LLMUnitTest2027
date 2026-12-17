using Xunit;

namespace focal.Tests
{
    public class Method_id_195Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFirstDateYearLessThanSecondDateYearReturnsTrue() { var instance = new Method_id_195(); bool result = instance.lessOREqual("15/06/2020", "15/06/2021"); Assert.True(result); }
[Fact] public void TestFirstDateYearGreaterThanSecondDateYearReturnsFalse() { var instance = new Method_id_195(); bool result = instance.lessOREqual("15/06/2022", "15/06/2021"); Assert.False(result); }
[Fact] public void TestSameYearFirstMonthLessThanSecondMonthReturnsTrue() { var instance = new Method_id_195(); bool result = instance.lessOREqual("15/05/2021", "15/06/2021"); Assert.True(result); }
[Fact] public void TestSameYearFirstMonthGreaterThanSecondMonthReturnsFalse() { var instance = new Method_id_195(); bool result = instance.lessOREqual("15/07/2021", "15/06/2021"); Assert.False(result); }
[Fact] public void TestSameYearSameMonthFirstDayLessThanSecondDayReturnsTrue() { var instance = new Method_id_195(); bool result = instance.lessOREqual("14/06/2021", "15/06/2021"); Assert.True(result); }
[Fact] public void TestSameYearSameMonthFirstDayEqualToSecondDayReturnsTrue() { var instance = new Method_id_195(); bool result = instance.lessOREqual("15/06/2021", "15/06/2021"); Assert.True(result); }
[Fact] public void TestSameYearSameMonthFirstDayGreaterThanSecondDayReturnsFalse() { var instance = new Method_id_195(); bool result = instance.lessOREqual("16/06/2021", "15/06/2021"); Assert.False(result); }
[Fact] public void TestSingleDigitDatesReturnsTrue() { var instance = new Method_id_195(); bool result = instance.lessOREqual("1/1/2020", "2/2/2021"); Assert.True(result); }
[Fact] public void TestSingleDigitDatesReturnsFalse() { var instance = new Method_id_195(); bool result = instance.lessOREqual("9/9/2022", "8/8/2021"); Assert.False(result); }
[Fact] public void TestBoundaryYearsReturnsTrue() { var instance = new Method_id_195(); bool result = instance.lessOREqual("31/12/1999", "01/01/2000"); Assert.True(result); }
[Fact] public void TestSameYearDifferentMonthsAndDaysReturnsTrue() { var instance = new Method_id_195(); bool result = instance.lessOREqual("01/01/2021", "31/12/2021"); Assert.True(result); }
[Fact] public void TestSameYearDifferentMonthsAndDaysReturnsFalse() { var instance = new Method_id_195(); bool result = instance.lessOREqual("31/12/2021", "01/01/2021"); Assert.False(result); }

    }
}
