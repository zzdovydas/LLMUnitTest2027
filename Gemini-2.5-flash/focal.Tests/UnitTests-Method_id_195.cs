using Xunit;

namespace focal.Tests
{
    public class Method_id_195Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void LessOREqualReturnsTrueWhenYearIsLess() { Method_id_195 instance = new Method_id_195(); string d1 = "01/01/2020"; string d2 = "01/01/2021"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void LessOREqualReturnsTrueWhenYearIsSameAndMonthIsLess() { Method_id_195 instance = new Method_id_195(); string d1 = "01/01/2020"; string d2 = "01/02/2020"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void LessOREqualReturnsTrueWhenYearMonthIsSameAndDayIsLess() { Method_id_195 instance = new Method_id_195(); string d1 = "01/01/2020"; string d2 = "02/01/2020"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void LessOREqualReturnsTrueWhenDatesAreEqual() { Method_id_195 instance = new Method_id_195(); string d1 = "15/07/2023"; string d2 = "15/07/2023"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void LessOREqualReturnsFalseWhenYearIsGreater() { Method_id_195 instance = new Method_id_195(); string d1 = "01/01/2021"; string d2 = "01/01/2020"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }
[Fact] public void LessOREqualReturnsFalseWhenYearIsSameAndMonthIsGreater() { Method_id_195 instance = new Method_id_195(); string d1 = "01/02/2020"; string d2 = "01/01/2020"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }
[Fact] public void LessOREqualReturnsFalseWhenYearMonthIsSameAndDayIsGreater() { Method_id_195 instance = new Method_id_195(); string d1 = "02/01/2020"; string d2 = "01/01/2020"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }
[Fact] public void LessOREqualHandlesSingleDigitDayMonthCorrectly() { Method_id_195 instance = new Method_id_195(); string d1 = "1/1/2020"; string d2 = "9/9/2020"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void LessOREqualHandlesMixedDigitDayMonthCorrectly() { Method_id_195 instance = new Method_id_195(); string d1 = "5/10/2020"; string d2 = "15/02/2020"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }

    }
}
