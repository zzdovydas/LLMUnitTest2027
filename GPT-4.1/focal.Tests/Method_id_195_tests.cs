using Xunit;

namespace focal.Tests
{
    public class Method_id_195Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void LessOrEqualFirstDateYearLessReturnsTrue() { var instance = new Method_id_195(); string d1 = "01/01/2020"; string d2 = "01/01/2021"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void LessOrEqualFirstDateYearGreaterReturnsFalse() { var instance = new Method_id_195(); string d1 = "01/01/2022"; string d2 = "01/01/2021"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }
[Fact] public void LessOrEqualFirstDateMonthLessReturnsTrue() { var instance = new Method_id_195(); string d1 = "01/05/2021"; string d2 = "01/06/2021"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void LessOrEqualFirstDateMonthGreaterReturnsFalse() { var instance = new Method_id_195(); string d1 = "01/07/2021"; string d2 = "01/06/2021"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }
[Fact] public void LessOrEqualFirstDateDayLessReturnsTrue() { var instance = new Method_id_195(); string d1 = "01/06/2021"; string d2 = "02/06/2021"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void LessOrEqualFirstDateDayEqualReturnsTrue() { var instance = new Method_id_195(); string d1 = "05/06/2021"; string d2 = "05/06/2021"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void LessOrEqualFirstDateDayGreaterReturnsFalse() { var instance = new Method_id_195(); string d1 = "10/06/2021"; string d2 = "05/06/2021"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }
[Fact] public void LessOrEqualSingleDigitMonthAndDayReturnsCorrectly() { var instance = new Method_id_195(); string d1 = "5/6/2021"; string d2 = "7/8/2021"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void LessOrEqualDifferentMonthSameYearReturnsFalse() { var instance = new Method_id_195(); string d1 = "01/12/2021"; string d2 = "01/05/2021"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }
[Fact] public void LessOrEqualDayAndMonthAreSmallerButYearGreaterReturnsFalse() { var instance = new Method_id_195(); string d1 = "01/01/2022"; string d2 = "31/12/2021"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }

    }
}
