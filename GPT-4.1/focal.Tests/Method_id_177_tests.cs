using Xunit;

namespace focal.Tests
{
    public class Method_id_177Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPasswordWithOnlyLettersReturnsTrue() { var result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits("abcABC"); Assert.True(result); }
[Fact] public void TestPasswordWithOnlyDigitsReturnsTrue() { var result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits("0123456789"); Assert.True(result); }
[Fact] public void TestPasswordWithLettersAndDigitsReturnsTrue() { var result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits("abc123XYZ"); Assert.True(result); }
[Fact] public void TestPasswordWithSpecialCharactersReturnsFalse() { var result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits("abc$123"); Assert.False(result); }
[Fact] public void TestPasswordWithSpaceReturnsFalse() { var result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits("abc 123"); Assert.False(result); }
[Fact] public void TestPasswordWithEmptyStringReturnsTrue() { var result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(""); Assert.True(result); }

    }
}
