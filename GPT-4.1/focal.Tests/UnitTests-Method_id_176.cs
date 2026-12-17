using Xunit;

namespace focal.Tests
{
    public class Method_id_176Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPasswordLengthLessThanMinCharsReturnsFalse() { var password = "abc"; int minChars = 5; int maxChars = 10; var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] public void TestPasswordLengthGreaterThanMaxCharsReturnsFalse() { var password = "abcdefghijklm"; int minChars = 5; int maxChars = 10; var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] public void TestPasswordLengthWithinBoundsReturnsTrue() { var password = "abcdef"; int minChars = 5; int maxChars = 10; var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestPasswordLengthEqualsMinCharsReturnsTrue() { var password = "abcde"; int minChars = 5; int maxChars = 10; var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestPasswordLengthEqualsMaxCharsReturnsTrue() { var password = "abcdefghij"; int minChars = 5; int maxChars = 10; var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestEmptyPasswordAndZeroBoundsReturnsTrue() { var password = ""; int minChars = 0; int maxChars = 0; var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestEmptyPasswordReturnsFalseWhenMinGreaterThanZero() { var password = ""; int minChars = 1; int maxChars = 5; var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }

    }
}
