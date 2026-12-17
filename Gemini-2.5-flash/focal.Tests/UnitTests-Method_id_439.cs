using Xunit;

namespace focal.Tests
{
    public class Method_id_439Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLcmPositiveNumbersNoCommonFactors() { int a = 3; int b = 5; int expected = 15; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLcmPositiveNumbersWithCommonFactors() { int a = 4; int b = 6; int expected = 12; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLcmOneNumberIsMultipleOfOther() { int a = 5; int b = 10; int expected = 10; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLcmOtherNumberIsMultipleOfOne() { int a = 10; int b = 5; int expected = 10; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLcmNumbersAreEqual() { int a = 7; int b = 7; int expected = 7; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLcmOneInputIsOne() { int a = 1; int b = 9; int expected = 9; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLcmOtherInputIsOne() { int a = 9; int b = 1; int expected = 9; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLcmBothInputsAreZero() { int a = 0; int b = 0; int expected = 0; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }

    }
}
