using Xunit;

namespace focal.Tests
{
    public class Method_id_196Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDatesEqualReturnsTrue() { var instance = new Method_id_196(); string d1 = "15/08/2023"; string d2 = "15/08/2023"; bool result = instance.equals(d1, d2); Assert.True(result); }
[Fact] public void TestDatesDifferentYearReturnsFalse() { var instance = new Method_id_196(); string d1 = "15/08/2023"; string d2 = "15/08/2024"; bool result = instance.equals(d1, d2); Assert.False(result); }
[Fact] public void TestDatesDifferentMonthReturnsFalse() { var instance = new Method_id_196(); string d1 = "15/08/2023"; string d2 = "15/09/2023"; bool result = instance.equals(d1, d2); Assert.False(result); }
[Fact] public void TestDatesDifferentDayReturnsFalse() { var instance = new Method_id_196(); string d1 = "15/08/2023"; string d2 = "16/08/2023"; bool result = instance.equals(d1, d2); Assert.False(result); }
[Fact] public void TestDatesWithLeadingZerosReturnTrue() { var instance = new Method_id_196(); string d1 = "05/08/2023"; string d2 = "5/8/2023"; bool result = instance.equals(d1, d2); Assert.True(result); }
[Fact] public void TestInvalidFormatThrowsFormatException() { var instance = new Method_id_196(); string d1 = "a/b/c"; string d2 = "1/2/3"; Assert.Throws<FormatException>(() => instance.equals(d1, d2)); }
[Fact] public void TestIncompleteDateThrowsIndexOutOfRangeException() { var instance = new Method_id_196(); string d1 = "1/2"; string d2 = "1/2/3"; Assert.Throws<IndexOutOfRangeException>(() => instance.equals(d1, d2)); }

    }
}
