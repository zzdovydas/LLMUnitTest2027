using Xunit;

namespace focal.Tests
{
    public class Method_id_253Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ValidDecimalWithLowercaseMSuffixReturnsTrue() { string input = "12.3m"; bool result = Method_id_253.IsValidDecimal(input); Assert.True(result); }
[Fact] public void ValidDecimalWithUppercaseMSuffixReturnsTrue() { string input = "45.6M"; bool result = Method_id_253.IsValidDecimal(input); Assert.True(result); }
[Fact] public void ValidDecimalWithoutSuffixReturnsTrue() { string input = "78.9"; bool result = Method_id_253.IsValidDecimal(input); Assert.True(result); }
[Fact] public void InvalidDecimalReturnsFalse() { string input = "abc"; bool result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] public void InvalidDecimalWithSuffixReturnsFalse() { string input = "abcm"; bool result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] public void EmptyStringReturnsFalse() { string input = ""; bool result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] public void JustSuffixReturnsFalse() { string input = "m"; bool result = Method_id_253.IsValidDecimal(input); Assert.False(result); }
[Fact] public void NullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_253.IsValidDecimal(input)); }

    }
}
