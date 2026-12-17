using Xunit;

namespace focal.Tests
{
    public class Method_id_398Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0, 0, 0, 0)] [InlineData(1, 0, 0, 1)] [InlineData(1, 0, 1, 1)] [InlineData(1, 1, 1, 0)] [InlineData(0, 0, 1, 0)] [InlineData(0, 1, 1, 1)] [InlineData(1, 0, 2, 1)] [InlineData(1, 1, 2, 0)] [InlineData(1, 2, 2, 0)] [InlineData(1, 3, 2, 1)] [InlineData(2, 3, 1, 1)] [InlineData(5, 2, 0, 1)] public void TestFindCharacterBinaryReturnsExpectedValue(int m, int k, int n, int expected) { int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(expected, actual); }
[Fact] public void TestFindCharacterBinaryZeroIterationsReturnsBitOfBinaryRepresentation() { int m = 2; int k = 1; int n = 0; int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(0, actual); }
[Fact] public void TestFindCharacterBinaryKOutOfRangeThrowsArgumentOutOfRangeException() { int m = 1; int k = 5; int n = 0; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_398.FindCharacterBinary(m, k, n)); }
[Fact] public void TestFindCharacterBinaryNegativeKThrowsArgumentOutOfRangeException() { int m = 1; int k = -1; int n = 1; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_398.FindCharacterBinary(m, k, n)); }
[Fact] public void TestFindCharacterBinaryNegativeMUsesTwosComplementRepresentation() { int m = -1; int k = 0; int n = 0; int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, actual); }
[Fact] public void TestFindCharacterBinaryMultipleIterationsLastCharacter() { int m = 1; int k = 7; int n = 3; int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(0, actual); }

    }
}
