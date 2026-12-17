using Xunit;

namespace focal.Tests
{
    public class Method_id_194Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestYearGreaterReturnsTrue() { var obj = new Method_id_194(); var result = obj.greaterOREqual("01/01/2021", "31/12/2020"); Assert.True(result); }
[Fact] public void TestYearLessReturnsFalse() { var obj = new Method_id_194(); var result = obj.greaterOREqual("31/12/2019", "01/01/2020"); Assert.False(result); }
[Fact] public void TestSameYearMonthGreaterReturnsTrue() { var obj = new Method_id_194(); var result = obj.greaterOREqual("01/05/2020", "31/04/2020"); Assert.True(result); }
[Fact] public void TestSameYearMonthLessReturnsFalse() { var obj = new Method_id_194(); var result = obj.greaterOREqual("31/03/2020", "01/04/2020"); Assert.False(result); }
[Fact] public void TestSameYearMonthDayGreaterReturnsTrue() { var obj = new Method_id_194(); var result = obj.greaterOREqual("15/06/2020", "10/06/2020"); Assert.True(result); }
[Fact] public void TestSameDateReturnsTrue() { var obj = new Method_id_194(); var result = obj.greaterOREqual("10/06/2020", "10/06/2020"); Assert.True(result); }
[Fact] public void TestSameYearMonthDayLessReturnsFalse() { var obj = new Method_id_194(); var result = obj.greaterOREqual("09/06/2020", "10/06/2020"); Assert.False(result); }
[Fact] public void TestInvalidFormatThrowsFormatException() { var obj = new Method_id_194(); Assert.Throws<FormatException>(() => obj.greaterOREqual("aa/bb/cc", "01/01/2020")); }
[Fact] public void TestMissingPartsThrowsIndexOutOfRangeException() { var obj = new Method_id_194(); Assert.Throws<IndexOutOfRangeException>(() => obj.greaterOREqual("01/01", "01/01/2020")); }
[Fact] public void TestNullFirstDateThrowsNullReferenceException() { var obj = new Method_id_194(); Assert.Throws<NullReferenceException>(() => obj.greaterOREqual(null, "01/01/2020")); }

    }
}
