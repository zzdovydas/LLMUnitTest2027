using Xunit;

namespace focal.Tests
{
    public class Method_id_325Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestBothInputsZeroReturnsMaximumInteger() { var method = new Method_id_325(); var result = method.FindGcd(0, 0); Assert.Equal(int.MaxValue, result); }
[Fact] void TestFirstInputZeroReturnsSecondInput() { var method = new Method_id_325(); var result = method.FindGcd(0, 15); Assert.Equal(15, result); }
[Fact] void TestSecondInputZeroReturnsFirstInput() { var method = new Method_id_325(); var result = method.FindGcd(21, 0); Assert.Equal(21, result); }
[Fact] void TestNonzeroInputsWithSingleRemainderStepReturnGcd() { var method = new Method_id_325(); var result = method.FindGcd(12, 4); Assert.Equal(4, result); }
[Fact] void TestNonzeroInputsWithMultipleRemainderStepsReturnGcd() { var method = new Method_id_325(); var result = method.FindGcd(1071, 462); Assert.Equal(21, result); }
[Fact] void TestFirstInputSmallerThanSecondInputReturnsGcd() { var method = new Method_id_325(); var result = method.FindGcd(6, 15); Assert.Equal(3, result); }
[Fact] void TestNegativeInputsReturnPositiveGcd() { var method = new Method_id_325(); var result = method.FindGcd(-48, -18); Assert.Equal(-6, result); }
[Fact] void TestMixedSignInputsReturnGcdAccordingToRemainderAlgorithm() { var method = new Method_id_325(); var result = method.FindGcd(-48, 18); Assert.Equal(6, result); }
[Fact] void TestMaximumAndMinimumInputsDoNotOverflow() { var method = new Method_id_325(); var result = method.FindGcd(int.MinValue, int.MaxValue); Assert.Equal(1, result); }

    }
}
