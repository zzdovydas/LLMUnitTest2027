using Xunit;

namespace focal.Tests
{
    public class Method_id_437Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(9, 2)] [InlineData(529, 4)] [InlineData(20, 1)] [InlineData(15, 0)] [InlineData(32, 0)] [InlineData(1041, 5)] [InlineData(1, 0)] [InlineData(5, 1)] [InlineData(0, 0)] [InlineData(6, 0)] public void TestFindBiggestBinaryGapReturnsExpected(int input, int expected) { int result = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(expected, result); }
[Fact] public void TestFindBiggestBinaryGapMultipleGapsReturnsLargest() { int input = 1161; int result = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(3, result); }
[Fact] public void TestFindBiggestBinaryGapLaterGapSmallerKeepsMax() { int input = 8969; int result = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(4, result); }
[Fact] public void TestFindBiggestBinaryGapNegativeNumberNoGap() { int input = -1; int result = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(0, result); }
[Fact] public void TestFindBiggestBinaryGapMaxIntNoGap() { int input = int.MaxValue; int result = Method_id_437.FindBiggestBinaryGap(input); Assert.Equal(0, result); }

    }
}
