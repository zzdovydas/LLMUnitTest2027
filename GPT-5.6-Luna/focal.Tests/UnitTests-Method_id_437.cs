using Xunit;

namespace focal.Tests
{
    public class Method_id_437Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestZeroReturnsZero()
{
    var input = 0;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(0, result);
}
[Fact]
void TestSingleOneReturnsZero()
{
    var input = 1;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(0, result);
}
[Fact]
void TestTrailingZeroDoesNotFormGap()
{
    var input = 2;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(0, result);
}
[Fact]
void TestConsecutiveOnesReturnZero()
{
    var input = 3;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(0, result);
}
[Fact]
void TestSingleBinaryGapReturnsItsLength()
{
    var input = 5;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(1, result);
}
[Fact]
void TestGapWithTwoZerosReturnsTwo()
{
    var input = 9;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(2, result);
}
[Fact]
void TestTrailingZerosAfterGapAreIgnored()
{
    var input = 20;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(1, result);
}
[Fact]
void TestLargestGapAmongMultipleGapsIsReturned()
{
    var input = 529;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(4, result);
}
[Fact]
void TestLongBinaryGapIsReturned()
{
    var input = 1041;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(5, result);
}
[Fact]
void TestAllOnesReturnZero()
{
    var input = int.MaxValue;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(0, result);
}
[Fact]
void TestMaximumPossibleBinaryGapReturnsTwentyNine()
{
    var input = 1073741825;
    var result = Method_id_437.FindBiggestBinaryGap(input);
    Assert.Equal(29, result);
}

    }
}
