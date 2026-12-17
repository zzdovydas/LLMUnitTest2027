using Xunit;

namespace focal.Tests
{
    public class Method_id_435Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsEmptyString() { var obj = new Method_id_435(); var result = obj.GetBinaryFromDecimal(0); Assert.Equal("", result); }
[Fact] public void TestNegativeReturnsEmptyString() { var obj = new Method_id_435(); var result = obj.GetBinaryFromDecimal(-5); Assert.Equal("", result); }
[Fact] public void TestOneReturnsOne() { var obj = new Method_id_435(); var result = obj.GetBinaryFromDecimal(1); Assert.Equal("1", result); }
[Fact] public void TestTwoReturnsTenBinary() { var obj = new Method_id_435(); var result = obj.GetBinaryFromDecimal(2); Assert.Equal("10", result); }
[Theory] [InlineData(5, "101")] [InlineData(8, "1000")] [InlineData(10, "1010")] [InlineData(255, "11111111")] public void TestPositiveNumbersReturnExpectedBinary(long input, string expected) { var obj = new Method_id_435(); var result = obj.GetBinaryFromDecimal(input); Assert.Equal(expected, result); }

    }
}
