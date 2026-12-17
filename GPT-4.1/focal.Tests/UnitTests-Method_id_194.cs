using Xunit;

namespace focal.Tests
{
    public class Method_id_194Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GreaterOREqualFirstDateHasGreaterYearReturnsTrue() { var instance = new Method_id_194(); var result = instance.greaterOREqual("01/01/2024", "31/12/2023"); Assert.True(result); }
[Fact] public void GreaterOREqualFirstDateHasSmallerYearReturnsFalse() { var instance = new Method_id_194(); var result = instance.greaterOREqual("01/01/2020", "31/12/2022"); Assert.False(result); }
[Fact] public void GreaterOREqualYearsEqualFirstDateHasGreaterMonthReturnsTrue() { var instance = new Method_id_194(); var result = instance.greaterOREqual("01/11/2021", "01/09/2021"); Assert.True(result); }
[Fact] public void GreaterOREqualYearsEqualFirstDateHasSmallerMonthReturnsFalse() { var instance = new Method_id_194(); var result = instance.greaterOREqual("01/09/2021", "01/11/2021"); Assert.False(result); }
[Fact] public void GreaterOREqualYearsMonthsEqualFirstDayGreaterReturnsTrue() { var instance = new Method_id_194(); var result = instance.greaterOREqual("15/04/2015", "10/04/2015"); Assert.True(result); }
[Fact] public void GreaterOREqualYearsMonthsEqualFirstDayEqualReturnsTrue() { var instance = new Method_id_194(); var result = instance.greaterOREqual("25/03/2019", "25/03/2019"); Assert.True(result); }
[Fact] public void GreaterOREqualYearsMonthsEqualFirstDayLessReturnsFalse() { var instance = new Method_id_194(); var result = instance.greaterOREqual("21/08/2018", "25/08/2018"); Assert.False(result); }

    }
}
