using Xunit;

namespace focal.Tests
{
    public class Method_id_88Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDoubleToStringWithMoreDecimalsThanPrecision() { double number = 1.23456; int precision = 2; string str = number.ToString(); char sep = str.Contains(",") ? ',' : '.'; string expected = "1" + sep + "23"; string actual = Method_id_88.doubleToString(number, precision); Assert.Equal(expected, actual); }
[Fact] public void TestDoubleToStringWithFewerDecimalsThanPrecision() { double number = 1.2; int precision = 4; string str = number.ToString(); char sep = str.Contains(",") ? ',' : '.'; string expected = "1" + sep + "2000"; string actual = Method_id_88.doubleToString(number, precision); Assert.Equal(expected, actual); }
[Fact] public void TestDoubleToStringWithNoDecimals() { double number = 42.0; int precision = 2; string expected = number.ToString(); string actual = Method_id_88.doubleToString(number, precision); Assert.Equal(expected, actual); }
[Fact] public void TestDoubleToStringWithZeroPrecision() { double number = 3.14; int precision = 0; string str = number.ToString(); char sep = str.Contains(",") ? ',' : '.'; string expected = "3" + sep; string actual = Method_id_88.doubleToString(number, precision); Assert.Equal(expected, actual); }

    }
}
