using Xunit;

namespace focal.Tests
{
    public class Method_id_280Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNumberWithLeadingZerosReturnsTrimedNumber() { string input = "00123"; string result = Method_id_280.fixZeros(input); Assert.Equal("123", result); }
[Fact] internal void TestNumberWithSingleLeadingZeroReturnsTrimedNumber() { string input = "0456"; string result = Method_id_280.fixZeros(input); Assert.Equal("456", result); }
[Fact] internal void TestNumberWithoutLeadingZerosReturnsSameNumber() { string input = "789"; string result = Method_id_280.fixZeros(input); Assert.Equal("789", result); }
[Fact] internal void TestSingleZeroReturnsZero() { string input = "0"; string result = Method_id_280.fixZeros(input); Assert.Equal("0", result); }
[Fact] internal void TestMultipleZerosReturnsZero() { string input = "0000"; string result = Method_id_280.fixZeros(input); Assert.Equal("0", result); }
[Fact] internal void TestEmptyStringReturnsZero() { string input = ""; string result = Method_id_280.fixZeros(input); Assert.Equal("0", result); }
[Fact] internal void TestNumberWithTrailingZerosKeepsTrailingZeros() { string input = "100"; string result = Method_id_280.fixZeros(input); Assert.Equal("100", result); }
[Fact] internal void TestNumberWithLeadingAndTrailingZerosRemovesOnlyLeading() { string input = "00100"; string result = Method_id_280.fixZeros(input); Assert.Equal("100", result); }
[Fact] internal void TestNumberWithManyLeadingZerosReturnsTrimedNumber() { string input = "000000789"; string result = Method_id_280.fixZeros(input); Assert.Equal("789", result); }

    }
}
