using Xunit;

namespace focal.Tests
{
    public class Method_id_439Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEqualPositiveInputsReturnInputValue() { var result = Method_id_439.LCM(7, 7); Assert.Equal(7, result); }
[Fact] void TestDifferentPositiveInputsReturnLeastCommonMultiple() { var result = Method_id_439.LCM(4, 6); Assert.Equal(12, result); }
[Fact] void TestReversedPositiveInputsReturnSameLeastCommonMultiple() { var result = Method_id_439.LCM(6, 4); Assert.Equal(12, result); }
[Fact] void TestBothZeroInputsReturnZero() { var result = Method_id_439.LCM(0, 0); Assert.Equal(0, result); }

    }
}
