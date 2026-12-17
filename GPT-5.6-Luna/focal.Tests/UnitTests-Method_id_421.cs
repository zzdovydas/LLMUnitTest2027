using Xunit;

namespace focal.Tests
{
    public class Method_id_421Tests
    {
        // Generated tests will be inserted below.
        [Theory]
[InlineData('G', true, false)]
[InlineData('C', true, true)]
[InlineData('T', false, true)]
[InlineData('A', false, false)]
[InlineData('g', true, false)]
[InlineData('c', true, true)]
[InlineData('t', false, true)]
[InlineData('\0', false, false)]
void TestCharToBitsReturnsExpectedFlags(char input, bool expectedFirst, bool expectedSecond)
{
    var expected = new[] { expectedFirst, expectedSecond };
    var actual = Method_id_421.CharToBits(input);
    Assert.Equal(expected, actual);
}

    }
}
