using Xunit;

namespace focal.Tests
{
    public class Method_id_436Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestZeroReturnsZero() { int result = Method_id_436.numSetBits(0); Assert.Equal(0, result); }
[Fact] internal void TestSingleOneReturnOne() { int result = Method_id_436.numSetBits(1); Assert.Equal(1, result); }
[Fact] internal void TestBinary11ReturnsTwo() { int result = Method_id_436.numSetBits(11); Assert.Equal(2, result); }
[Fact] internal void TestBinary101ReturnsTwo() { int result = Method_id_436.numSetBits(101); Assert.Equal(2, result); }
[Fact] internal void TestBinary111ReturnsThree() { int result = Method_id_436.numSetBits(111); Assert.Equal(3, result); }
[Fact] internal void TestBinary1010ReturnsTwo() { int result = Method_id_436.numSetBits(1010); Assert.Equal(2, result); }
[Fact] internal void TestBinary1111ReturnsFour() { int result = Method_id_436.numSetBits(1111); Assert.Equal(4, result); }
[Fact] internal void TestBinary10000ReturnsOne() { int result = Method_id_436.numSetBits(10000); Assert.Equal(1, result); }
[Fact] internal void TestBinary100000ReturnsOne() { int result = Method_id_436.numSetBits(100000); Assert.Equal(1, result); }
[Fact] internal void TestBinary10101ReturnsThree() { int result = Method_id_436.numSetBits(10101); Assert.Equal(3, result); }
[Fact] internal void TestBinary11111ReturnsFive() { int result = Method_id_436.numSetBits(11111); Assert.Equal(5, result); }
[Fact] internal void TestLargeBinaryNumber() { int result = Method_id_436.numSetBits(1010101010); Assert.Equal(5, result); }
[Fact] internal void TestAllZeroesReturnsZero() { int result = Method_id_436.numSetBits(0); Assert.Equal(0, result); }
[Fact] internal void TestSingleDigitOneReturnsOne() { int result = Method_id_436.numSetBits(1); Assert.Equal(1, result); }
[Fact] internal void TestMaxLongValue() { int result = Method_id_436.numSetBits(1111111111111111111); Assert.Equal(19, result); }

    }
}
