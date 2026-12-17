using Xunit;

namespace focal.Tests
{
    public class Method_id_177Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyPasswordReturnsTrue() { var password = string.Empty; var result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] void TestLettersAndDigitsPasswordReturnsTrue() { var password = "Abc123"; var result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] void TestPasswordWithNonLetterOrDigitReturnsFalse() { var password = "abc!123"; var result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.False(result); }
[Fact] void TestNullPasswordThrowsNullReferenceException() { var password = (string)null; System.Action action = () => Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.Throws<System.NullReferenceException>(action); }

    }
}
