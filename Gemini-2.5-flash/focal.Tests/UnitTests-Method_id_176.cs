using Xunit;

namespace focal.Tests
{
    public class Method_id_176Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPasswordLengthWithinMinimumBounds() { string password = "abcde"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestPasswordLengthWithinMaximumBounds() { string password = "abcdefghij"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestPasswordLengthWithinMiddleBounds() { string password = "abcdefg"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestPasswordLengthTooShort() { string password = "abcd"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] public void TestPasswordLengthTooLong() { string password = "abcdefghijk"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] public void TestEmptyPasswordWithinZeroBounds() { string password = ""; int minChars = 0; int maxChars = 0; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestEmptyPasswordTooShortForNonZeroMin() { string password = ""; int minChars = 1; int maxChars = 5; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] public void TestPasswordTooLongForZeroMax() { string password = "a"; int minChars = 0; int maxChars = 0; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] public void TestPasswordLengthExactlyMinAndMax() { string password = "12345"; int minChars = 5; int maxChars = 5; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestPasswordLengthLessThanExactMinAndMax() { string password = "1234"; int minChars = 5; int maxChars = 5; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] public void TestPasswordLengthMoreThanExactMinAndMax() { string password = "123456"; int minChars = 5; int maxChars = 5; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }

    }
}
