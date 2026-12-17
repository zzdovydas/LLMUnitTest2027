using Xunit;

namespace focal.Tests
{
    public class Method_id_196Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEqualDatesReturnsTrue() { var obj = new Method_id_196(); var result = obj.equals("15/08/2020", "15/08/2020"); Assert.True(result); }
[Fact] public void TestDifferentDayReturnsFalse() { var obj = new Method_id_196(); var result = obj.equals("15/08/2020", "16/08/2020"); Assert.False(result); }
[Fact] public void TestDifferentMonthReturnsFalse() { var obj = new Method_id_196(); var result = obj.equals("15/08/2020", "15/09/2020"); Assert.False(result); }
[Fact] public void TestDifferentYearReturnsFalse() { var obj = new Method_id_196(); var result = obj.equals("15/08/2020", "15/08/2021"); Assert.False(result); }
[Fact] public void TestLeadingZerosEqualReturnsTrue() { var obj = new Method_id_196(); var result = obj.equals("05/03/2020", "5/3/2020"); Assert.True(result); }
[Fact] public void TestNullFirstDateThrowsNullReferenceException() { var obj = new Method_id_196(); Assert.Throws<NullReferenceException>(() => obj.equals(null, "15/08/2020")); }
[Fact] public void TestNullSecondDateThrowsNullReferenceException() { var obj = new Method_id_196(); Assert.Throws<NullReferenceException>(() => obj.equals("15/08/2020", null)); }
[Fact] public void TestInvalidFormatFirstDateThrowsIndexOutOfRangeException() { var obj = new Method_id_196(); Assert.Throws<IndexOutOfRangeException>(() => obj.equals("15-08-2020", "15/08/2020")); }
[Fact] public void TestInvalidFormatSecondDateThrowsIndexOutOfRangeException() { var obj = new Method_id_196(); Assert.Throws<IndexOutOfRangeException>(() => obj.equals("15/08/2020", "15/08")); }
[Fact] public void TestNonNumericDateThrowsFormatException() { var obj = new Method_id_196(); Assert.Throws<FormatException>(() => obj.equals("aa/bb/cccc", "15/08/2020")); }

    }
}
