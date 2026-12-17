using Xunit;

namespace focal.Tests
{
    public class Method_id_253Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidDecimalWithoutSuffixReturnsTrue() { var result = Method_id_253.IsValidDecimal("123"); Assert.True(result); }
[Fact] public void TestValidDecimalWithLowercaseSuffixReturnsTrue() { var result = Method_id_253.IsValidDecimal("123m"); Assert.True(result); }
[Fact] public void TestValidDecimalWithUppercaseSuffixReturnsTrue() { var result = Method_id_253.IsValidDecimal("456M"); Assert.True(result); }
[Fact] public void TestNegativeDecimalWithSuffixReturnsTrue() { var result = Method_id_253.IsValidDecimal("-5m"); Assert.True(result); }
[Fact] public void TestNonNumericStringReturnsFalse() { var result = Method_id_253.IsValidDecimal("abc"); Assert.False(result); }
[Fact] public void TestNonNumericStringWithSuffixReturnsFalse() { var result = Method_id_253.IsValidDecimal("abcm"); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsFalse() { var result = Method_id_253.IsValidDecimal(""); Assert.False(result); }
[Fact] public void TestOnlySuffixReturnsFalse() { var result = Method_id_253.IsValidDecimal("m"); Assert.False(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_253.IsValidDecimal(null)); }

    }
}
