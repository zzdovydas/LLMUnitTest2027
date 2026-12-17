using Xunit;

namespace focal.Tests
{
    public class Method_id_461Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CheckNumberWithPalindromeNumberReturnsTrue() { var input = "12321"; var result = Method_id_461.CheckNumber(input); Assert.True(result); }
[Fact] public void CheckNumberWithNonPalindromeNumberReturnsFalse() { var input = "12345"; var result = Method_id_461.CheckNumber(input); Assert.False(result); }
[Fact] public void CheckNumberWithSingleCharacterReturnsTrue() { var input = "9"; var result = Method_id_461.CheckNumber(input); Assert.True(result); }
[Fact] public void CheckNumberWithEmptyStringReturnsTrue() { var input = string.Empty; var result = Method_id_461.CheckNumber(input); Assert.True(result); }
[Fact] public void CheckNumberWithTwoDifferentCharactersReturnsFalse() { var input = "12"; var result = Method_id_461.CheckNumber(input); Assert.False(result); }
[Fact] public void CheckNumberWithTwoSameCharactersReturnsTrue() { var input = "11"; var result = Method_id_461.CheckNumber(input); Assert.True(result); }
[Fact] public void CheckNumberWithNullInputThrowsArgumentNullException() { Assert.Throws<ArgumentNullException>(() => Method_id_461.CheckNumber(null)); }

    }
}
