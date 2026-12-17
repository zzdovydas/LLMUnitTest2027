using Xunit;

namespace focal.Tests
{
    public class Method_id_280Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLeadingZerosAreTrimmed() { string input = "000123"; string result = Method_id_280.fixZeros(input); Assert.Equal("123", result); }
[Fact] public void TestAllZerosReturnsSingleZero() { string input = "0000"; string result = Method_id_280.fixZeros(input); Assert.Equal("0", result); }
[Fact] public void TestEmptyStringReturnsZero() { string input = ""; string result = Method_id_280.fixZeros(input); Assert.Equal("0", result); }
[Fact] public void TestNoLeadingZerosReturnsSameString() { string input = "456"; string result = Method_id_280.fixZeros(input); Assert.Equal("456", result); }
[Fact] public void TestSingleZeroReturnsZero() { string input = "0"; string result = Method_id_280.fixZeros(input); Assert.Equal("0", result); }
[Fact] public void TestTrailingAndInnerZerosArePreserved() { string input = "0100200"; string result = Method_id_280.fixZeros(input); Assert.Equal("100200", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_280.fixZeros(input)); }

    }
}
