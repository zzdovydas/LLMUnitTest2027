using Xunit;

namespace focal.Tests
{
    public class Method_id_196Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void EqualsIdenticalDatesReturnsTrue() { var instance = new Method_id_196(); var result = instance.equals("01/02/2003", "01/02/2003"); Assert.True(result); }
[Fact] public void EqualsDifferentDaysReturnsFalse() { var instance = new Method_id_196(); var result = instance.equals("02/02/2003", "01/02/2003"); Assert.False(result); }
[Fact] public void EqualsDifferentMonthsReturnsFalse() { var instance = new Method_id_196(); var result = instance.equals("01/03/2003", "01/02/2003"); Assert.False(result); }
[Fact] public void EqualsDifferentYearsReturnsFalse() { var instance = new Method_id_196(); var result = instance.equals("01/02/2004", "01/02/2003"); Assert.False(result); }
[Fact] public void EqualsThrowsFormatExceptionOnInvalidFormatFirstInput() { var instance = new Method_id_196(); Assert.Throws<FormatException>(() => instance.equals("notadate", "01/02/2003")); }
[Fact] public void EqualsThrowsFormatExceptionOnInvalidFormatSecondInput() { var instance = new Method_id_196(); Assert.Throws<FormatException>(() => instance.equals("01/02/2003", "notadate")); }
[Fact] public void EqualsThrowsArgumentNullExceptionOnNullFirstInput() { var instance = new Method_id_196(); Assert.Throws<ArgumentNullException>(() => instance.equals(null, "01/02/2003")); }
[Fact] public void EqualsThrowsArgumentNullExceptionOnNullSecondInput() { var instance = new Method_id_196(); Assert.Throws<ArgumentNullException>(() => instance.equals("01/02/2003", null)); }
[Fact] public void EqualsThrowsIndexOutOfRangeExceptionOnIncompleteFirstInput() { var instance = new Method_id_196(); Assert.Throws<IndexOutOfRangeException>(() => instance.equals("01/02", "01/02/2003")); }
[Fact] public void EqualsThrowsIndexOutOfRangeExceptionOnIncompleteSecondInput() { var instance = new Method_id_196(); Assert.Throws<IndexOutOfRangeException>(() => instance.equals("01/02/2003", "01/02")); }

    }
}
