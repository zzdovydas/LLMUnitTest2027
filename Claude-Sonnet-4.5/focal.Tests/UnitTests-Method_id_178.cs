using Xunit;

namespace focal.Tests
{
    public class Method_id_178Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPasswordWithEnoughDigitsReturnsTrue() { string password = "abc123def"; int minDigits = 3; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] internal void TestPasswordWithExactMinDigitsReturnsTrue() { string password = "a1b2c3"; int minDigits = 3; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] internal void TestPasswordWithMoreThanMinDigitsReturnsTrue() { string password = "12345abc"; int minDigits = 3; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] internal void TestPasswordWithFewerDigitsReturnsFalse() { string password = "abc12"; int minDigits = 3; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] internal void TestPasswordWithNoDigitsReturnsFalse() { string password = "abcdef"; int minDigits = 1; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] internal void TestPasswordWithOnlyDigitsReturnsTrue() { string password = "123456"; int minDigits = 5; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] internal void TestEmptyPasswordWithZeroMinDigitsReturnsTrue() { string password = ""; int minDigits = 0; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] internal void TestEmptyPasswordWithPositiveMinDigitsReturnsFalse() { string password = ""; int minDigits = 1; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] internal void TestPasswordWithSpecialCharactersAndDigits() { string password = "p@ssw0rd123!"; int minDigits = 4; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] internal void TestPasswordWithOneDigitAndMinDigitsOne() { string password = "password1"; int minDigits = 1; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] internal void TestPasswordWithOneDigitAndMinDigitsTwo() { string password = "password1"; int minDigits = 2; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }

    }
}
