using Xunit;

namespace focal.Tests
{
    public class Method_id_476Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData('A', 1, 'B')] [InlineData('B', 2, 'D')] [InlineData('Z', 1, 'A')] [InlineData('Z', 2, 'B')] public void TestUppercaseLettersWrappedCorrectly(char input, int key, char expected) { var instance = new Method_id_476(); var result = instance.GetEncryptedLetter(input, key); Assert.Equal(expected, result); }
[Theory] [InlineData('a', 1, 'b')] [InlineData('x', 3, 'a')] [InlineData('z', 1, 'a')] [InlineData('z', 2, 'b')] public void TestLowercaseLettersWrappedCorrectly(char input, int key, char expected) { var instance = new Method_id_476(); var result = instance.GetEncryptedLetter(input, key); Assert.Equal(expected, result); }
[Theory] [InlineData('1', 5)] [InlineData('@', 3)] [InlineData('[', 10)] [InlineData(' ', 7)] public void TestNonAlphaCharactersReturnThemselves(char input, int key) { var instance = new Method_id_476(); var result = instance.GetEncryptedLetter(input, key); Assert.Equal(input, result); }
[Theory] [InlineData('A', 0)] [InlineData('m', 0)] [InlineData('1', 0)] [InlineData('z', 0)] public void TestZeroKeyReturnsSameCharacter(char input, int key) { var instance = new Method_id_476(); var result = instance.GetEncryptedLetter(input, key); Assert.Equal(input, result); }

    }
}
