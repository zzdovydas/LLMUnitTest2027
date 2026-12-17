using Xunit;

namespace focal.Tests
{
    public class Method_id_67Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeOneReturnsOne() { int x = -1; int result = Method_id_67.tenExponent(x); Assert.Equal(1, result); }
[Fact] public void TestLessThanNegativeOneReturnsOne() { int x = -5; int result = Method_id_67.tenExponent(x); Assert.Equal(1, result); }
[Fact] public void TestZeroReturnsTen() { int x = 0; int result = Method_id_67.tenExponent(x); Assert.Equal(10, result); }
[Theory] [InlineData(1, 100)] [InlineData(2, 1000)] [InlineData(3, 10000)] [InlineData(8, 1000000000)] public void TestPositiveInputsReturnPowerOfTen(int x, int expected) { int result = Method_id_67.tenExponent(x); Assert.Equal(expected, result); }
[Fact] public void TestOverflowWrapsAround() { int x = 9; int result = Method_id_67.tenExponent(x); Assert.Equal(1410065408, result); }

    }
}
