using Xunit;

namespace focal.Tests
{
    public class Method_id_194Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GreaterOREqualYearIsGreaterReturnsTrue() { Method_id_194 instance = new Method_id_194(); string d1 = "01/01/2001"; string d2 = "01/01/2000"; bool result = instance.greaterOREqual(d1, d2); Assert.True(result); }
[Fact] public void GreaterOREqualYearIsLessReturnsFalse() { Method_id_194 instance = new Method_id_194(); string d1 = "01/01/2000"; string d2 = "01/01/2001"; bool result = instance.greaterOREqual(d1, d2); Assert.False(result); }
[Fact] public void GreaterOREqualSameYearMonthIsGreaterReturnsTrue() { Method_id_194 instance = new Method_id_194(); string d1 = "01/02/2000"; string d2 = "01/01/2000"; bool result = instance.greaterOREqual(d1, d2); Assert.True(result); }
[Fact] public void GreaterOREqualSameYearMonthIsLessReturnsFalse() { Method_id_194 instance = new Method_id_194(); string d1 = "01/01/2000"; string d2 = "01/02/2000"; bool result = instance.greaterOREqual(d1, d2); Assert.False(result); }
[Fact] public void GreaterOREqualSameYearMonthDayIsGreaterReturnsTrue() { Method_id_194 instance = new Method_id_194(); string d1 = "02/01/2000"; string d2 = "01/01/2000"; bool result = instance.greaterOREqual(d1, d2); Assert.True(result); }
[Fact] public void GreaterOREqualSameYearMonthDayIsEqualReturnsTrue() { Method_id_194 instance = new Method_id_194(); string d1 = "01/01/2000"; string d2 = "01/01/2000"; bool result = instance.greaterOREqual(d1, d2); Assert.True(result); }
[Fact] public void GreaterOREqualSameYearMonthDayIsLessReturnsFalse() { Method_id_194 instance = new Method_id_194(); string d1 = "01/01/2000"; string d2 = "02/01/2000"; bool result = instance.greaterOREqual(d1, d2); Assert.False(result); }

    }
}
