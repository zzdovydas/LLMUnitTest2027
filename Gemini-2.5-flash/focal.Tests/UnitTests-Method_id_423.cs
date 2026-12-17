using Xunit;

namespace focal.Tests
{
    public class Method_id_423Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFlipAGivenAExpectedT() { char input = 'A'; char expected = 'T'; char actual = Method_id_423.Flip(input); Assert.Equal(expected, actual); }
[Fact] public void TestFlipTGivenTExpectedA() { char input = 'T'; char expected = 'A'; char actual = Method_id_423.Flip(input); Assert.Equal(expected, actual); }
[Fact] public void TestFlipGGivenGExpectedC() { char input = 'G'; char expected = 'C'; char actual = Method_id_423.Flip(input); Assert.Equal(expected, actual); }
[Fact] public void TestFlipCGivenCExpectedG() { char input = 'C'; char expected = 'G'; char actual = Method_id_423.Flip(input); Assert.Equal(expected, actual); }
[Fact] public void TestFlipLowercaseAGivenAExpectedT() { char input = 'a'; char expected = 'T'; char actual = Method_id_423.Flip(input); Assert.Equal(expected, actual); }
[Fact] public void TestFlipLowercaseTGivenTExpectedA() { char input = 't'; char expected = 'A'; char actual = Method_id_423.Flip(input); Assert.Equal(expected, actual); }
[Fact] public void TestFlipLowercaseGGivenGExpectedC() { char input = 'g'; char expected = 'C'; char actual = Method_id_423.Flip(input); Assert.Equal(expected, actual); }
[Fact] public void TestFlipLowercaseCGivenCExpectedG() { char input = 'c'; char expected = 'G'; char actual = Method_id_423.Flip(input); Assert.Equal(expected, actual); }
[Fact] public void TestFlipInvalidCharThrowsArgumentOutOfRangeException() { char input = 'X'; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_423.Flip(input)); }

    }
}
