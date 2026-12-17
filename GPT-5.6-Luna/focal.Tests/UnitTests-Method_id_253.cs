using Xunit;

namespace focal.Tests
{
    public class Method_id_253Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestValidDecimalWithoutSuffixReturnsTrue() { var input = "123"; var result = Method_id_253.IsValidDecimal(input); Assert.True(result); }
[Fact] void TestInvalidDecimalWithoutSuffixReturnsFalse() { var input = "notadecimal"; var result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] void TestValidDecimalWithLowercaseSuffixReturnsTrue() { var input = "123m"; var result = Method_id_253.IsValidDecimal(input); Assert.True(result); }
[Fact] void TestValidDecimalWithUppercaseSuffixReturnsTrue() { var input = "123M"; var result = Method_id_253.IsValidDecimal(input); Assert.True(result); }
[Fact] void TestInvalidDecimalWithSuffixReturnsFalse() { var input = "notadecimalm"; var result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] void TestSuffixOnlyReturnsFalse() { var input = "m"; var result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] void TestEmptyInputReturnsFalse() { var input = ""; var result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] void TestWhitespaceInputReturnsFalse() { var input = "   "; var result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] void TestDecimalWithSurroundingWhitespaceReturnsTrue() { var input = " 123 "; var result = Method_id_253.IsValidDecimal(input); Assert.True(result); }
[Fact] void TestMultipleSuffixCharactersReturnsFalse() { var input = "123mm"; var result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] void TestOverflowingDecimalReturnsFalse() { var input = "79228162514264337593543950336"; var result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] void TestNullInputThrowsNullReferenceException() { var input = (string)null; Assert.Throws<System.NullReferenceException>(() => Method_id_253.IsValidDecimal(input)); }

    }
}
