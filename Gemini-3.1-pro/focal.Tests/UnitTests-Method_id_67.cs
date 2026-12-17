using Xunit;

namespace focal.Tests
{
    public class Method_id_67Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTenExponentNegativeValueReturnsOne() { int input = -5; int result = Method_id_67.tenExponent(input); Assert.Equal(1, result); }
[Fact] public void TestTenExponentZeroReturnsTen() { int input = 0; int result = Method_id_67.tenExponent(input); Assert.Equal(10, result); }
[Fact] public void TestTenExponentTwoReturnsOneThousand() { int input = 2; int result = Method_id_67.tenExponent(input); Assert.Equal(1000, result); }

    }
}
