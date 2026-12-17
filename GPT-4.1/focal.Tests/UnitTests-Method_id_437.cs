using Xunit;

namespace focal.Tests
{
    public class Method_id_437Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestInputWithNoZerosReturnsZero() { var result = Method_id_437.FindBiggestBinaryGap(15); Assert.Equal(0, result); }
[Fact] public void TestInputWithSingleBinaryGap() { var result = Method_id_437.FindBiggestBinaryGap(9); Assert.Equal(2, result); }
[Fact] public void TestInputWithMultipleBinaryGapsReturnsLargest() { var result = Method_id_437.FindBiggestBinaryGap(529); Assert.Equal(4, result); }
[Fact] public void TestInputWithNoSurroundedZerosReturnsZero() { var result = Method_id_437.FindBiggestBinaryGap(32); Assert.Equal(0, result); }
[Fact] public void TestInputOfOneReturnsZero() { var result = Method_id_437.FindBiggestBinaryGap(1); Assert.Equal(0, result); }
[Fact] public void TestInputOfZeroReturnsZero() { var result = Method_id_437.FindBiggestBinaryGap(0); Assert.Equal(0, result); }
[Fact] public void TestLargeBinaryGapWithTrailingZeros() { var result = Method_id_437.FindBiggestBinaryGap(1041); Assert.Equal(5, result); }
[Fact] public void TestInputWithNoOnesReturnsZero() { var result = Method_id_437.FindBiggestBinaryGap(0); Assert.Equal(0, result); }

    }
}
