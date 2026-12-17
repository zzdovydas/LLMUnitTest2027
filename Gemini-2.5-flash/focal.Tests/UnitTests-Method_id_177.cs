using Xunit;

namespace focal.Tests
{
    public class Method_id_177Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullPasswordThrowsNullReferenceException() { Assert.Throws<System.NullReferenceException>(() => Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(null)); }
[Fact] public void TestEmptyPasswordReturnsTrue() { string password = String.Empty; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] public void TestOnlyLettersReturnsTrue() { string password = "abcdefGHIJ"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] public void TestOnlyDigitsReturnsTrue() { string password = "0123456789"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] public void TestLettersAndDigitsReturnsTrue() { string password = "aBc123DeF456"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] public void TestPasswordWithSpaceReturnsFalse() { string password = "password with space"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.False(result); }
[Fact] public void TestPasswordWithSpecialCharacterReturnsFalse() { string password = "password!"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.False(result); }
[Fact] public void TestPasswordStartsAndContainsSpecialCharReturnsFalse() { string password = "!password123"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.False(result); }
[Fact] public void TestPasswordEndsWithSpecialCharReturnsFalse() { string password = "password123?"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.False(result); }
[Fact] public void TestPasswordContainsSpecialCharInMiddleReturnsFalse() { string password = "pass_word123"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.False(result); }

    }
}
