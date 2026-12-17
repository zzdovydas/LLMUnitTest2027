using Xunit;

namespace focal.Tests
{
    public class Method_id_196Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEqualDatesReturnsTrue() { var sut = new Method_id_196(); var result = sut.equals("01/02/2020", "01/02/2020"); Assert.True(result); }
[Fact] void TestDifferentYearsReturnsFalse() { var sut = new Method_id_196(); var result = sut.equals("01/02/2020", "01/02/2021"); Assert.False(result); }
[Fact] void TestDifferentMonthsWithSameYearReturnsFalse() { var sut = new Method_id_196(); var result = sut.equals("01/02/2020", "01/03/2020"); Assert.False(result); }
[Fact] void TestDifferentDaysWithSameYearAndMonthReturnsFalse() { var sut = new Method_id_196(); var result = sut.equals("01/02/2020", "02/02/2020"); Assert.False(result); }
[Fact] void TestNumericallyEquivalentDatePartsReturnTrue() { var sut = new Method_id_196(); var result = sut.equals("01/02/0020", "1/2/20"); Assert.True(result); }
[Fact] void TestAdditionalDatePartsAreIgnored() { var sut = new Method_id_196(); var result = sut.equals("01/02/2020/extra", "1/2/20"); Assert.True(result); }
[Fact] void TestNullFirstDateThrowsNullReferenceException() { var sut = new Method_id_196(); Assert.Throws<NullReferenceException>(() => sut.equals(null, "01/02/2020")); }
[Fact] void TestNullSecondDateThrowsNullReferenceException() { var sut = new Method_id_196(); Assert.Throws<NullReferenceException>(() => sut.equals("01/02/2020", null)); }
[Fact] void TestNonNumericDatePartThrowsFormatException() { var sut = new Method_id_196(); Assert.Throws<FormatException>(() => sut.equals("01/invalid/2020", "01/02/2020")); }
[Fact] void TestMissingDatePartThrowsIndexOutOfRangeException() { var sut = new Method_id_196(); Assert.Throws<IndexOutOfRangeException>(() => sut.equals("01/02", "01/02/2020")); }
[Fact] void TestOutOfRangeIntegerDatePartThrowsOverflowException() { var sut = new Method_id_196(); Assert.Throws<OverflowException>(() => sut.equals("2147483648/02/2020", "01/02/2020")); }

    }
}
