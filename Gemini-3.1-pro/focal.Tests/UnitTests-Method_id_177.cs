using Xunit;

namespace focal.Tests
{
    public class Method_id_177Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPasswordWithLettersAndDigitsReturnsTrue() { string password = "Password123"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] public void TestPasswordWithSpecialCharactersReturnsFalse() { string password = "Password123!"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.False(result); }
[Fact] public void TestEmptyPasswordReturnsTrue() { string password = ""; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] public void TestNullPasswordThrowsNullReferenceException() { string password = null; Assert.Throws<NullReferenceException>(() => Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password)); }

    }
}
