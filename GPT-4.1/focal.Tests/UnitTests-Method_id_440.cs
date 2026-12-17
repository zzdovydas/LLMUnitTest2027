using Xunit;

namespace focal.Tests
{
    public class Method_id_440Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(12, 18, 6)] [InlineData(18, 12, 6)] [InlineData(100, 10, 10)] [InlineData(17, 13, 1)] [InlineData(0, 5, 1)] [InlineData(5, 0, 1)] public void TestBasicGCDCases(int a, int b, int expected) { var result = Method_id_440.GCD(a, b); Assert.Equal(expected, result); }
[Fact] public void TestBothZeroReturnsOne() { var result = Method_id_440.GCD(0, 0); Assert.Equal(1, result); }
[Fact] public void TestNegativeInputs() { var result = Method_id_440.GCD(-12, -18); Assert.Equal(1, result); }
[Fact] public void TestFirstAndSecondAreEqual() { var result = Method_id_440.GCD(9, 9); Assert.Equal(9, result); }
[Theory] [InlineData(1, 1, 1)] [InlineData(1, 7, 1)] [InlineData(7, 1, 1)] public void TestWhenEitherIsOne(int a, int b, int expected) { var result = Method_id_440.GCD(a, b); Assert.Equal(expected, result); }

    }
}
