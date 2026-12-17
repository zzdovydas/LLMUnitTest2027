using Xunit;

namespace focal.Tests
{
    public class Method_id_423Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData('A', 'T')] [InlineData('a', 'T')] [InlineData('T', 'A')] [InlineData('t', 'A')] [InlineData('G', 'C')] [InlineData('g', 'C')] [InlineData('C', 'G')] [InlineData('c', 'G')] void TestFlipValidCharacters(char input, char expected) { var value = input; var expectedValue = expected; var actual = Method_id_423.Flip(value); Assert.Equal(expectedValue, actual); }
[Theory] [InlineData('X')] [InlineData('x')] [InlineData('N')] [InlineData('n')] [InlineData('1')] [InlineData(' ')] void TestFlipInvalidCharactersThrows(char input) { var value = input; var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_423.Flip(value)); Assert.Equal("c", exception.ParamName); }

    }
}
