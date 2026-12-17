using Xunit;

namespace focal.Tests
{
    public class Method_id_439Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLCMSameNumbersReturnsSameNumber() { int a = 7; int b = 7; int expected = 7; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLCMCoPrimeNumbersReturnsProduct() { int a = 3; int b = 5; int expected = 15; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLCMFirstNumberLargerMultipleReturnsFirst() { int a = 6; int b = 2; int expected = 6; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLCMSecondNumberLargerMultipleReturnsSecond() { int a = 2; int b = 6; int expected = 6; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLCMWithCommonFactorsReturnsCorrectLCM() { int a = 12; int b = 15; int expected = 60; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }
[Fact] public void TestLCMBothZeroReturnsZero() { int a = 0; int b = 0; int expected = 0; int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }

    }
}
