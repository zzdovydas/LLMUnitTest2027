using Xunit;

namespace focal.Tests
{
    public class Method_id_436Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumSetBitsZeroReturnsZero() { long input = 0; int expected = 0; int actual = Method_id_436.numSetBits(input); Assert.Equal(expected, actual); }
[Fact] public void TestNumSetBitsNegativeReturnsZero() { long input = -101; int expected = 0; int actual = Method_id_436.numSetBits(input); Assert.Equal(expected, actual); }
[Fact] public void TestNumSetBitsPositiveWithoutZerosReturnsCount() { long input = 111; int expected = 3; int actual = Method_id_436.numSetBits(input); Assert.Equal(expected, actual); }
[Fact] public void TestNumSetBitsPositiveWithZerosReturnsCount() { long input = 1010; int expected = 2; int actual = Method_id_436.numSetBits(input); Assert.Equal(expected, actual); }

    }
}
