using Xunit;

namespace focal.Tests
{
    public class Method_id_178Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEnoughDigitsReturnsTrue() { string password = "abc123"; int minDigits = 3; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void TestNotEnoughDigitsReturnsFalse() { string password = "abc1"; int minDigits = 3; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] public void TestExactDigitsReturnsTrue() { string password = "a1b2"; int minDigits = 2; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void TestEmptyPasswordZeroMinDigitsReturnsTrue() { string password = ""; int minDigits = 0; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void TestEmptyPasswordPositiveMinDigitsReturnsFalse() { string password = ""; int minDigits = 1; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] public void TestNoDigitsNegativeMinDigitsReturnsTrue() { string password = "abcdef"; int minDigits = -1; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void TestNullPasswordThrowsNullReferenceException() { string password = null; int minDigits = 1; Assert.Throws<NullReferenceException>(() => Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits)); }

    }
}
