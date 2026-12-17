using Xunit;

namespace focal.Tests
{
    public class Method_id_67Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroExponentReturnsTen() { var result = Method_id_67.tenExponent(0); Assert.Equal(10, result); }
[Fact] public void TestOneExponentReturnsHundred() { var result = Method_id_67.tenExponent(1); Assert.Equal(100, result); }
[Fact] public void TestNegativeExponentReturnsOne() { var result = Method_id_67.tenExponent(-1); Assert.Equal(1, result); }
[Fact] public void TestLargeExponentReturnsExpectedValue() { var result = Method_id_67.tenExponent(3); Assert.Equal(10000, result); }
[Fact] public void TestHighNegativeExponentReturnsOne() { var result = Method_id_67.tenExponent(-100); Assert.Equal(1, result); }

    }
}
