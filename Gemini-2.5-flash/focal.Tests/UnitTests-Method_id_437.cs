using Xunit;

namespace focal.Tests
{
    public class Method_id_437Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindBiggestBinaryGapWithZeroInputReturnsZero() { int N = 0; int expected = 0; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }
[Fact] public void TestFindBiggestBinaryGapWithOneInputReturnsZero() { int N = 1; int expected = 0; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }
[Fact] public void TestFindBiggestBinaryGapWithNoZerosReturnsZero() { int N = 7; int expected = 0; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }
[Fact] public void TestFindBiggestBinaryGapWithTrailingZerosReturnsZero() { int N = 32; int expected = 0; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }
[Fact] public void TestFindBiggestBinaryGapWithLeadingZerosAndNoGapsReturnsZero() { int N = 8; int expected = 0; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }
[Fact] public void TestFindBiggestBinaryGapWithSingleGapReturnsCorrectValue() { int N = 9; int expected = 2; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }
[Fact] public void TestFindBiggestBinaryGapWithMultipleGapsReturnsLargest() { int N = 1041; int expected = 5; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }
[Fact] public void TestFindBiggestBinaryGapWithMultipleGapsAndAdjacentOnes() { int N = 529; int expected = 4; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }
[Fact] public void TestFindBiggestBinaryGapWithAnotherMultiGapExample() { int N = 328; int expected = 2; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }
[Fact] public void TestFindBiggestBinaryGapWithMaxIntReturnsZero() { int N = int.MaxValue; int expected = 0; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }
[Fact] public void TestFindBiggestBinaryGapWithLargestPossibleGap() { int N = 1073741825; int expected = 29; int actual = Method_id_437.FindBiggestBinaryGap(N); Assert.Equal(expected, actual); }

    }
}
