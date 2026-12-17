using Xunit;

namespace focal.Tests
{
    public class Method_id_280Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumberWithLeadingZerosReturnsCorrectly() { string number = "00123"; string expected = "123"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }
[Fact] public void TestNumberIsSingleZeroReturnsZero() { string number = "0"; string expected = "0"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }
[Fact] public void TestNumberIsMultipleZerosReturnsZero() { string number = "000"; string expected = "0"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }
[Fact] public void TestNumberWithoutLeadingZerosReturnsSameNumber() { string number = "123"; string expected = "123"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyStringReturnsZero() { string number = ""; string expected = "0"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }

    }
}
