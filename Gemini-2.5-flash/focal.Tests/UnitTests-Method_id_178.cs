using Xunit;

namespace focal.Tests
{
    public class Method_id_178Tests
    {
        // Generated tests will be inserted below.
[Fact] public void TestEmptyPasswordWithZeroMinDigitsReturnsTrue() { string password = ""; int minDigits = 0; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void TestEmptyPasswordWithPositiveMinDigitsReturnsFalse() { string password = ""; int minDigits = 1; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] public void TestPasswordWithNoDigitsAndZeroMinDigitsReturnsTrue() { string password = "abc"; int minDigits = 0; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void TestPasswordWithNoDigitsAndPositiveMinDigitsReturnsFalse() { string password = "abc"; int minDigits = 1; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] public void TestPasswordWithEnoughDigitsReturnsTrue() { string password = "a1b2c"; int minDigits = 2; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void TestPasswordWithMoreThanEnoughDigitsReturnsTrue() { string password = "a1b2c3"; int minDigits = 2; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void TestPasswordWithNotEnoughDigitsReturnsFalse() { string password = "a1b2c"; int minDigits = 3; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] public void TestPasswordWithOnlyDigitsAndEnoughDigitsReturnsTrue() { string password = "12345"; int minDigits = 5; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }
[Fact] public void TestPasswordWithOnlyDigitsAndNotEnoughDigitsReturnsFalse() { string password = "123"; int minDigits = 5; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.False(result); }
[Fact] public void TestPasswordWithNegativeMinDigitsReturnsTrue() { string password = "abc"; int minDigits = -1; bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.True(result); }

    }
}
