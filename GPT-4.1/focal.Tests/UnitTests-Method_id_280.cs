using Xunit;

namespace focal.Tests
{
    public class Method_id_280Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAllZerosReturnsZero() { var number = "0000"; var result = Method_id_280.fixZeros(number); Assert.Equal("0", result); }
[Fact] public void TestNoLeadingZerosReturnsNumber() { var number = "12345"; var result = Method_id_280.fixZeros(number); Assert.Equal("12345", result); }
[Fact] public void TestLeadingZerosWithDigitsReturnsTrimmed() { var number = "00012345"; var result = Method_id_280.fixZeros(number); Assert.Equal("12345", result); }
[Fact] public void TestEmptyStringReturnsZero() { var number = ""; var result = Method_id_280.fixZeros(number); Assert.Equal("0", result); }
[Fact] public void TestSingleZeroReturnsZero() { var number = "0"; var result = Method_id_280.fixZeros(number); Assert.Equal("0", result); }
[Fact] public void TestLeadingAndTrailingZerosReturnsTrimmed() { var number = "0001234000"; var result = Method_id_280.fixZeros(number); Assert.Equal("1234000", result); }

    }
}
