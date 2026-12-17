using Xunit;

namespace focal.Tests
{
    public class Method_id_176Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPasswordWithinBoundsReturnsTrue() { string password = "password"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestPasswordShorterThanMinReturnsFalse() { string password = "pass"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] public void TestPasswordLongerThanMaxReturnsFalse() { string password = "password123"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] public void TestPasswordLengthEqualsMinReturnsTrue() { string password = "hello"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestPasswordLengthEqualsMaxReturnsTrue() { string password = "helloworld"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestEmptyPasswordReturnsFalseIfMinIsGreaterThanZero() { string password = ""; int minChars = 1; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] public void TestEmptyPasswordReturnsTrueIfMinIsZero() { string password = ""; int minChars = 0; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] public void TestNullPasswordThrowsNullReferenceException() { string password = null; int minChars = 5; int maxChars = 10; Assert.Throws<NullReferenceException>(() => Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars)); }

    }
}
