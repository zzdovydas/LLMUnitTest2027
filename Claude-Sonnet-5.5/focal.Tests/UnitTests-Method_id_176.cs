using Xunit;

namespace focal.Tests
{
    public class Method_id_176Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPasswordWithinBoundsReturnsTrue() { bool result = Method_id_176.IsPasswordInCorrectBounds("abcde", 3, 10); Assert.True(result); }
[Fact] public void TestPasswordTooShortReturnsFalse() { bool result = Method_id_176.IsPasswordInCorrectBounds("ab", 3, 10); Assert.False(result); }
[Fact] public void TestPasswordTooLongReturnsFalse() { bool result = Method_id_176.IsPasswordInCorrectBounds("abcdefghijk", 3, 10); Assert.False(result); }
[Fact] public void TestPasswordExactlyMinLengthReturnsTrue() { bool result = Method_id_176.IsPasswordInCorrectBounds("abc", 3, 10); Assert.True(result); }
[Fact] public void TestPasswordExactlyMaxLengthReturnsTrue() { bool result = Method_id_176.IsPasswordInCorrectBounds("abcdefghij", 3, 10); Assert.True(result); }
[Fact] public void TestEmptyPasswordWithMinZeroReturnsTrue() { bool result = Method_id_176.IsPasswordInCorrectBounds("", 0, 5); Assert.True(result); }
[Fact] public void TestEmptyPasswordWithMinGreaterThanZeroReturnsFalse() { bool result = Method_id_176.IsPasswordInCorrectBounds("", 1, 5); Assert.False(result); }
[Fact] public void TestNullPasswordThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_176.IsPasswordInCorrectBounds(null, 1, 5)); }

    }
}
