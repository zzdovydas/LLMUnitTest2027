using Xunit;

namespace focal.Tests
{
    public class Method_id_2Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSqrtValidOperandReturnsFormattedResult() { var obj = new Method_id_2(); string result = obj.unaryCalculate("â", "16"); string expected = (4.0).ToString("N6"); Assert.Equal(expected, result); }
[Fact] public void TestSqrtIntegerPartTooLongReturnsE() { var obj = new Method_id_2(); string result = obj.unaryCalculate("â", "10000000000000000000"); Assert.Equal("E", result); }
[Fact] public void TestSqrtWithCustomMaxOutputSizeReturnsE() { var obj = new Method_id_2(); string result = obj.unaryCalculate("â", "10000", 2); Assert.Equal("E", result); }
[Fact] public void TestReciprocalValidOperandReturnsFormattedResult() { var obj = new Method_id_2(); string result = obj.unaryCalculate("1/x", "4"); string expected = (0.25).ToString("N6"); Assert.Equal(expected, result); }
[Fact] public void TestReciprocalZeroOperandReturnsE() { var obj = new Method_id_2(); string result = obj.unaryCalculate("1/x", "0"); Assert.Equal("E", result); }
[Fact] public void TestReciprocalIntegerPartTooLongReturnsE() { var obj = new Method_id_2(); string result = obj.unaryCalculate("1/x", "0.000000001"); Assert.Equal("E", result); }
[Fact] public void TestUnknownOperatorReturnsE() { var obj = new Method_id_2(); string result = obj.unaryCalculate("unknown", "5"); Assert.Equal("E", result); }

    }
}
