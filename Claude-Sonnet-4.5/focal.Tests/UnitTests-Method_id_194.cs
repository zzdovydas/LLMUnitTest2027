using Xunit;

namespace focal.Tests
{
    public class Method_id_194Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFirstDateYearGreaterThanSecondDateYearReturnsTrue() { var instance = new Method_id_194(); var result = instance.greaterOREqual("15/06/2024", "15/06/2023"); Assert.True(result); }
[Fact] public void TestFirstDateYearLessThanSecondDateYearReturnsFalse() { var instance = new Method_id_194(); var result = instance.greaterOREqual("15/06/2022", "15/06/2023"); Assert.False(result); }
[Fact] public void TestSameYearFirstMonthGreaterThanSecondMonthReturnsTrue() { var instance = new Method_id_194(); var result = instance.greaterOREqual("15/08/2023", "15/06/2023"); Assert.True(result); }
[Fact] public void TestSameYearFirstMonthLessThanSecondMonthReturnsFalse() { var instance = new Method_id_194(); var result = instance.greaterOREqual("15/04/2023", "15/06/2023"); Assert.False(result); }
[Fact] public void TestSameYearSameMonthFirstDayGreaterThanSecondDayReturnsTrue() { var instance = new Method_id_194(); var result = instance.greaterOREqual("20/06/2023", "15/06/2023"); Assert.True(result); }
[Fact] public void TestSameYearSameMonthFirstDayLessThanSecondDayReturnsFalse() { var instance = new Method_id_194(); var result = instance.greaterOREqual("10/06/2023", "15/06/2023"); Assert.False(result); }
[Fact] public void TestSameYearSameMonthSameDayReturnsTrue() { var instance = new Method_id_194(); var result = instance.greaterOREqual("15/06/2023", "15/06/2023"); Assert.True(result); }
[Fact] public void TestSingleDigitDatesReturnsCorrectResult() { var instance = new Method_id_194(); var result = instance.greaterOREqual("5/3/2023", "4/2/2022"); Assert.True(result); }
[Fact] public void TestSameYearSameMonthEqualDaysReturnsTrue() { var instance = new Method_id_194(); var result = instance.greaterOREqual("01/01/2020", "01/01/2020"); Assert.True(result); }
[Fact] public void TestDifferentYearsEqualMonthsEqualDaysFirstGreaterReturnsTrue() { var instance = new Method_id_194(); var result = instance.greaterOREqual("15/06/2025", "15/06/2024"); Assert.True(result); }

    }
}
