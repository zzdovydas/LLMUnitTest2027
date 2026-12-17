using Xunit;

namespace focal.Tests
{
    public class Method_id_437Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBinaryGapForNineReturnsTwo() { int input = 9; int expected = 2; int actual = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(expected, actual); }
[Fact] public void TestBinaryGapForFiveHundredTwentyNineReturnsFour() { int input = 529; int expected = 4; int actual = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(expected, actual); }
[Fact] public void TestBinaryGapForTwentyReturnsOne() { int input = 20; int expected = 1; int actual = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(expected, actual); }
[Fact] public void TestBinaryGapForFifteenReturnsZero() { int input = 15; int expected = 0; int actual = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(expected, actual); }
[Fact] public void TestBinaryGapForThirtyTwoReturnsZero() { int input = 32; int expected = 0; int actual = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(expected, actual); }
[Fact] public void TestBinaryGapForZeroReturnsZero() { int input = 0; int expected = 0; int actual = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(expected, actual); }
[Fact] public void TestBinaryGapForNegativeOneReturnsZero() { int input = -1; int expected = 0; int actual = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(expected, actual); }

    }
}
