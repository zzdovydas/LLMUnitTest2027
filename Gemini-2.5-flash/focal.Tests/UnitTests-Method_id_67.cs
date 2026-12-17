using Xunit;

namespace focal.Tests
{
    public class Method_id_67Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0, 10)] [InlineData(1, 100)] [InlineData(2, 1000)] [InlineData(8, 1000000000)] [InlineData(-1, 1)] [InlineData(-5, 1)] public void TestTenExponentVariousInputs(int x, int expected){int actual = Method_id_67.tenExponent(x);Assert.Equal(expected, actual);}
[Fact] public void TestTenExponentPositiveInputCausesOverflow(){int x = 9;int expectedOverflowValue = 1410065408;int actual = Method_id_67.tenExponent(x);Assert.Equal(expectedOverflowValue, actual);}

    }
}
