using Xunit;

namespace focal.Tests
{
    public class Method_id_280Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestInputWithLeadingZerosReturnsTrimmedNumber() { string number = "00123"; string expected = "123"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }
[Fact] public void TestInputWithOnlyZerosReturnsSingleZero() { string number = "0000"; string expected = "0"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }
[Fact] public void TestInputWithNoLeadingZerosReturnsSameNumber() { string number = "456"; string expected = "456"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyStringReturnsSingleZero() { string number = ""; string expected = "0"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }
[Fact] public void TestNullInputThrowsArgumentNullException() { Assert.Throws<ArgumentNullException>(() => Method_id_280.fixZeros(null)); }
[Fact] public void TestInputWithTrailingZerosReturnsSameNumber() { string number = "100"; string expected = "100"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }
[Fact] public void TestInputWithSingleZeroReturnsSingleZero() { string number = "0"; string expected = "0"; string actual = Method_id_280.fixZeros(number); Assert.Equal(expected, actual); }

    }
}
