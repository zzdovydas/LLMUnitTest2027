using Xunit;

namespace focal.Tests
{
    public class Method_id_423Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData('A', 'T')] [InlineData('a', 'T')] public void FlipReturnsTForAOrALower(char input, char expected) { var result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Theory] [InlineData('T', 'A')] [InlineData('t', 'A')] public void FlipReturnsAForTOrTLower(char input, char expected) { var result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Theory] [InlineData('G', 'C')] [InlineData('g', 'C')] public void FlipReturnsCForGOrGLower(char input, char expected) { var result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Theory] [InlineData('C', 'G')] [InlineData('c', 'G')] public void FlipReturnsGForCOrCLower(char input, char expected) { var result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Fact] public void FlipThrowsArgumentOutOfRangeExceptionForInvalidInput() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_423.Flip('X')); }

    }
}
