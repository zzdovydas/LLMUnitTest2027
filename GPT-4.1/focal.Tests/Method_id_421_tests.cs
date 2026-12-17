using Xunit;

namespace focal.Tests
{
    public class Method_id_421Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData('G', true, false)] [InlineData('g', true, false)] [InlineData('C', true, true)] [InlineData('c', true, true)] [InlineData('T', false, true)] [InlineData('t', false, true)] [InlineData('A', false, false)] [InlineData('a', false, false)] [InlineData('X', false, false)] [InlineData('x', false, false)] public void TestCharToBitsVariousInputs(char input, bool expectedFirst, bool expectedSecond) { var result = Method_id_421.CharToBits(input); Assert.Equal(2, result.Length); Assert.Equal(expectedFirst, result[0]); Assert.Equal(expectedSecond, result[1]); }

    }
}
