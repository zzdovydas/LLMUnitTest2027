using Xunit;

namespace focal.Tests
{
    public class Method_id_196Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEqualDatesReturnsTrue() { var instance = new Method_id_196(); var result = instance.equals("15/03/2023", "15/03/2023"); Assert.True(result); }
[Fact] internal void TestDifferentDaysReturnsFalse() { var instance = new Method_id_196(); var result = instance.equals("15/03/2023", "16/03/2023"); Assert.False(result); }
[Fact] internal void TestDifferentMonthsReturnsFalse() { var instance = new Method_id_196(); var result = instance.equals("15/03/2023", "15/04/2023"); Assert.False(result); }
[Fact] internal void TestDifferentYearsReturnsFalse() { var instance = new Method_id_196(); var result = instance.equals("15/03/2023", "15/03/2024"); Assert.False(result); }
[Fact] internal void TestDifferentDaysAndMonthsReturnsFalse() { var instance = new Method_id_196(); var result = instance.equals("15/03/2023", "16/04/2023"); Assert.False(result); }
[Fact] internal void TestDifferentDaysAndYearsReturnsFalse() { var instance = new Method_id_196(); var result = instance.equals("15/03/2023", "16/03/2024"); Assert.False(result); }
[Fact] internal void TestDifferentMonthsAndYearsReturnsFalse() { var instance = new Method_id_196(); var result = instance.equals("15/03/2023", "15/04/2024"); Assert.False(result); }
[Fact] internal void TestAllDifferentReturnsFalse() { var instance = new Method_id_196(); var result = instance.equals("15/03/2023", "20/06/2025"); Assert.False(result); }
[Fact] internal void TestSingleDigitDatesReturnsTrue() { var instance = new Method_id_196(); var result = instance.equals("5/3/2023", "5/3/2023"); Assert.True(result); }
[Fact] internal void TestLeapYearDatesReturnsTrue() { var instance = new Method_id_196(); var result = instance.equals("29/02/2020", "29/02/2020"); Assert.True(result); }

    }
}
