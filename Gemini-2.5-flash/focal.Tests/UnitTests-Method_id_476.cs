using Xunit;

namespace focal.Tests
{
    public class Method_id_476Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData('A', 0, 'A')] [InlineData('A', 1, 'B')] [InlineData('Z', 1, 'A')] [InlineData('A', 25, 'Z')] [InlineData('A', 26, 'A')] [InlineData('A', 27, 'B')] [InlineData('M', 5, 'R')] [InlineData('Z', 52, 'Z')] [InlineData('Z', 53, 'A')] [InlineData('B', 100, 'X')] public void TestUppercaseCharacters(char ch, int ky, char expected) { Method_id_476 instance = new Method_id_476(); char actual = instance.GetEncryptedLetter(ch, ky); Assert.Equal(expected, actual); }
[Theory] [InlineData('a', 0, 'a')] [InlineData('a', 1, 'b')] [InlineData('z', 1, 'a')] [InlineData('a', 25, 'z')] [InlineData('a', 26, 'a')] [InlineData('a', 27, 'b')] [InlineData('m', 5, 'r')] [InlineData('z', 52, 'z')] [InlineData('z', 53, 'a')] [InlineData('b', 100, 'x')] public void TestLowercaseCharacters(char ch, int ky, char expected) { Method_id_476 instance = new Method_id_476(); char actual = instance.GetEncryptedLetter(ch, ky); Assert.Equal(expected, actual); }
[Theory] [InlineData(' ', 5, ' ')] [InlineData('5', 10, '5')] [InlineData('!', 3, '!')] [InlineData('@', 1, '@')] [InlineData('[', 1, '[')] [InlineData('{', 1, '{')] [InlineData('~', 10, '~')] [InlineData('Ā', 5, 'Ā')] public void TestNonAlphabeticCharacters(char ch, int ky, char expected) { Method_id_476 instance = new Method_id_476(); char actual = instance.GetEncryptedLetter(ch, ky); Assert.Equal(expected, actual); }
[Theory] [InlineData('A', -1, 'A')] [InlineData('Z', -10, 'Z')] [InlineData('a', -5, 'a')] [InlineData('z', -100, 'z')] [InlineData('!', -3, '!')] [InlineData('5', -7, '5')] public void TestNegativeKeyReturnsOriginalCharacter(char ch, int ky, char expected) { Method_id_476 instance = new Method_id_476(); char actual = instance.GetEncryptedLetter(ch, ky); Assert.Equal(expected, actual); }

    }
}
