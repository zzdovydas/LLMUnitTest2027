using Xunit;

namespace focal.Tests
{
    public class Method_id_476Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData('A', 1, 'B')] [InlineData('M', 5, 'R')] public void TestUppercaseLetterNoWrapReturnsShiftedCharacter(char input, int key, char expected) { var instance = new Method_id_476(); var result = instance.GetEncryptedLetter(input, key); Assert.Equal(expected, result); }
[Theory] [InlineData('Z', 1, 'A')] [InlineData('Y', 5, 'D')] [InlineData('A', 26, 'A')] public void TestUppercaseLetterWithWrapReturnsShiftedCharacter(char input, int key, char expected) { var instance = new Method_id_476(); var result = instance.GetEncryptedLetter(input, key); Assert.Equal(expected, result); }
[Theory] [InlineData('a', 1, 'b')] [InlineData('m', 5, 'r')] public void TestLowercaseLetterNoWrapReturnsShiftedCharacter(char input, int key, char expected) { var instance = new Method_id_476(); var result = instance.GetEncryptedLetter(input, key); Assert.Equal(expected, result); }
[Theory] [InlineData('z', 1, 'a')] [InlineData('y', 5, 'd')] [InlineData('a', 26, 'a')] public void TestLowercaseLetterWithWrapReturnsShiftedCharacter(char input, int key, char expected) { var instance = new Method_id_476(); var result = instance.GetEncryptedLetter(input, key); Assert.Equal(expected, result); }
[Theory] [InlineData('@', 5, '@')] [InlineData('[', 3, '[')] [InlineData('`', 1, '`')] [InlineData('{', 10, '{')] [InlineData('1', 2, '1')] public void TestNonAlphabeticCharactersReturnsOriginalCharacter(char input, int key, char expected) { var instance = new Method_id_476(); var result = instance.GetEncryptedLetter(input, key); Assert.Equal(expected, result); }
[Theory] [InlineData('A', 0, 'A')] [InlineData('z', 0, 'z')] [InlineData('M', -1, 'M')] public void TestZeroOrNegativeKeyReturnsOriginalCharacter(char input, int key, char expected) { var instance = new Method_id_476(); var result = instance.GetEncryptedLetter(input, key); Assert.Equal(expected, result); }

    }
}
