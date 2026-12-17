using Xunit;

namespace focal.Tests
{
    public class Method_id_440Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestALessThanBWithCommonDivisorsReturnsGreatest() { int a = 4; int b = 8; int result = Method_id_440.GCD(a, b); Assert.Equal(4, result); }
[Fact] public void TestAGreaterThanBWithCommonDivisorsReturnsGreatest() { int a = 8; int b = 4; int result = Method_id_440.GCD(a, b); Assert.Equal(4, result); }
[Fact] public void TestNoCommonDivisorExceptOneReturnsOne() { int a = 7; int b = 5; int result = Method_id_440.GCD(a, b); Assert.Equal(1, result); }
[Fact] public void TestBothOneReturnsOne() { int a = 1; int b = 1; int result = Method_id_440.GCD(a, b); Assert.Equal(1, result); }
[Fact] public void TestFirstDividesButSecondDoesNotReturnsCorrectGCD() { int a = 6; int b = 8; int result = Method_id_440.GCD(a, b); Assert.Equal(2, result); }
[Fact] public void TestNegativeInputsReturnsOne() { int a = -5; int b = -5; int result = Method_id_440.GCD(a, b); Assert.Equal(1, result); }

    }
}
