using Xunit;

namespace focal.Tests
{
    public class Method_id_423Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData('A', 'T')] [InlineData('T', 'A')] [InlineData('G', 'C')] [InlineData('C', 'G')] public void TestFlipUppercaseReturnsComplement(char input, char expected) { char actual = Method_id_423.Flip(input); Assert.Equal(expected, actual); }
[Theory] [InlineData('a', 'T')] [InlineData('t', 'A')] [InlineData('g', 'C')] [InlineData('c', 'G')] public void TestFlipLowercaseReturnsComplement(char input, char expected) { char actual = Method_id_423.Flip(input); Assert.Equal(expected, actual); }
[Theory] [InlineData('X')] [InlineData('N')] [InlineData('1')] [InlineData(' ')] public void TestFlipInvalidCharacterThrowsArgumentOutOfRangeException(char input) { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_423.Flip(input)); }

    }
}
