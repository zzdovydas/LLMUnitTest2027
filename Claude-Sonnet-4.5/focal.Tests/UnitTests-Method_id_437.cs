using Xunit;

namespace focal.Tests
{
    public class Method_id_437Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNoBinaryGapReturnsZero() { int result = Method_id_437.FindBiggestBinaryGap(5); Assert.Equal(0, result); }
[Fact] internal void TestSingleBinaryGapReturnsCorrectCount() { int result = Method_id_437.FindBiggestBinaryGap(9); Assert.Equal(2, result); }
[Fact] internal void TestMultipleBinaryGapsReturnsLargest() { int result = Method_id_437.FindBiggestBinaryGap(529); Assert.Equal(4, result); }
[Fact] internal void TestBinaryGapAtEnd() { int result = Method_id_437.FindBiggestBinaryGap(20); Assert.Equal(1, result); }
[Fact] internal void TestNoTrailingOneReturnsZero() { int result = Method_id_437.FindBiggestBinaryGap(8); Assert.Equal(0, result); }
[Fact] internal void TestPowerOfTwoReturnsZero() { int result = Method_id_437.FindBiggestBinaryGap(1024); Assert.Equal(0, result); }
[Fact] internal void TestNumberWithOnlyOnesReturnsZero() { int result = Method_id_437.FindBiggestBinaryGap(7); Assert.Equal(0, result); }
[Fact] internal void TestLargeNumberWithMultipleGaps() { int result = Method_id_437.FindBiggestBinaryGap(1041); Assert.Equal(5, result); }
[Fact] internal void TestNumberOneReturnsZero() { int result = Method_id_437.FindBiggestBinaryGap(1); Assert.Equal(0, result); }
[Fact] internal void TestNumberTwoReturnsZero() { int result = Method_id_437.FindBiggestBinaryGap(2); Assert.Equal(0, result); }
[Fact] internal void TestNumberWithSingleZeroBetweenOnes() { int result = Method_id_437.FindBiggestBinaryGap(5); Assert.Equal(0, result); }
[Fact] internal void TestNumberWithTwoConsecutiveGaps() { int result = Method_id_437.FindBiggestBinaryGap(6); Assert.Equal(0, result); }
[Fact] internal void TestMaxCountUpdatedMultipleTimes() { int result = Method_id_437.FindBiggestBinaryGap(328); Assert.Equal(2, result); }
[Fact] internal void TestLargestGapInMiddle() { int result = Method_id_437.FindBiggestBinaryGap(561); Assert.Equal(3, result); }

    }
}
