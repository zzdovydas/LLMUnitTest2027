using Xunit;

namespace focal.Tests
{
    public class Method_id_176Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPasswordWithinBoundsReturnsTrue() { string password = "test1234"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] internal void TestPasswordAtMinimumBoundaryReturnsTrue() { string password = "12345"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] internal void TestPasswordAtMaximumBoundaryReturnsTrue() { string password = "1234567890"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] internal void TestPasswordBelowMinimumBoundaryReturnsFalse() { string password = "1234"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] internal void TestPasswordAboveMaximumBoundaryReturnsFalse() { string password = "12345678901"; int minChars = 5; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] internal void TestEmptyPasswordReturnsFalse() { string password = ""; int minChars = 1; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.False(result); }
[Fact] internal void TestEmptyPasswordWithZeroMinReturnsTrue() { string password = ""; int minChars = 0; int maxChars = 10; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }
[Fact] internal void TestSingleCharacterPasswordWithinBoundsReturnsTrue() { string password = "a"; int minChars = 1; int maxChars = 5; bool result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars); Assert.True(result); }

    }
}
