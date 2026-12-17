using Xunit;

namespace focal.Tests
{
    public class Method_id_178Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PasswordWithEnoughDigitsReturnsTrue() { var password = "abc123"; int minDigits = 3; var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void PasswordWithMoreThanEnoughDigitsReturnsTrue() { var password = "1a2b3c4d5"; int minDigits = 3; var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void PasswordWithNotEnoughDigitsReturnsFalse() { var password = "abc12"; int minDigits = 3; var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] public void PasswordWithNoDigitsReturnsFalse() { var password = "abcdef"; int minDigits = 1; var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] public void PasswordEmptyReturnsFalseWhenMinDigitsPositive() { var password = ""; int minDigits = 1; var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] public void PasswordEmptyReturnsTrueWhenMinDigitsZero() { var password = ""; int minDigits = 0; var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void PasswordWithDigitsReturnsTrueWhenMinDigitsZero() { var password = "12ab"; int minDigits = 0; var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }

    }
}
