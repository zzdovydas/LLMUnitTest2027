using Xunit;

namespace focal.Tests
{
    public class Method_id_195Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestYearLessThanReturnsTrue() { Method_id_195 instance = new Method_id_195(); string d1 = "10/10/2020"; string d2 = "10/10/2021"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void TestYearEqualMonthLessThanReturnsTrue() { Method_id_195 instance = new Method_id_195(); string d1 = "10/09/2020"; string d2 = "10/10/2020"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void TestYearEqualMonthEqualDayLessThanReturnsTrue() { Method_id_195 instance = new Method_id_195(); string d1 = "09/10/2020"; string d2 = "10/10/2020"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void TestYearEqualMonthEqualDayEqualReturnsTrue() { Method_id_195 instance = new Method_id_195(); string d1 = "10/10/2020"; string d2 = "10/10/2020"; bool result = instance.lessOREqual(d1, d2); Assert.True(result); }
[Fact] public void TestYearEqualMonthEqualDayGreaterThanReturnsFalse() { Method_id_195 instance = new Method_id_195(); string d1 = "11/10/2020"; string d2 = "10/10/2020"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }
[Fact] public void TestYearEqualMonthGreaterThanReturnsFalse() { Method_id_195 instance = new Method_id_195(); string d1 = "10/11/2020"; string d2 = "10/10/2020"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }
[Fact] public void TestYearGreaterThanReturnsFalse() { Method_id_195 instance = new Method_id_195(); string d1 = "10/10/2021"; string d2 = "10/10/2020"; bool result = instance.lessOREqual(d1, d2); Assert.False(result); }

    }
}
