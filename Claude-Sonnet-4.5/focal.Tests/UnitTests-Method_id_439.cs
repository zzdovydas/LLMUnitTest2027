using Xunit;

namespace focal.Tests
{
    public class Method_id_439Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLCMWithSameNumbers() { int a = 5; int b = 5; int result = Method_id_439.LCM(a, b); Assert.Equal(5, result); }
[Fact] public void TestLCMWithCoprimePairs() { int a = 3; int b = 5; int result = Method_id_439.LCM(a, b); Assert.Equal(15, result); }
[Fact] public void TestLCMWithOneNumberMultipleOfOther() { int a = 4; int b = 8; int result = Method_id_439.LCM(a, b); Assert.Equal(8, result); }
[Fact] public void TestLCMWithOtherNumberMultipleOfFirst() { int a = 12; int b = 6; int result = Method_id_439.LCM(a, b); Assert.Equal(12, result); }
[Fact] public void TestLCMWithSmallNumbers() { int a = 2; int b = 3; int result = Method_id_439.LCM(a, b); Assert.Equal(6, result); }
[Fact] public void TestLCMWithLargerNumbers() { int a = 12; int b = 18; int result = Method_id_439.LCM(a, b); Assert.Equal(36, result); }
[Fact] public void TestLCMWhenFirstMultipleLessThanSecond() { int a = 4; int b = 6; int result = Method_id_439.LCM(a, b); Assert.Equal(12, result); }
[Fact] public void TestLCMWhenSecondMultipleLessThanFirst() { int a = 6; int b = 4; int result = Method_id_439.LCM(a, b); Assert.Equal(12, result); }
[Fact] public void TestLCMWithOne() { int a = 1; int b = 5; int result = Method_id_439.LCM(a, b); Assert.Equal(5, result); }
[Fact] public void TestLCMWithBothOnes() { int a = 1; int b = 1; int result = Method_id_439.LCM(a, b); Assert.Equal(1, result); }
[Fact] public void TestLCMWithPrimeNumbers() { int a = 7; int b = 11; int result = Method_id_439.LCM(a, b); Assert.Equal(77, result); }
[Fact] public void TestLCMWithConsecutiveNumbers() { int a = 9; int b = 10; int result = Method_id_439.LCM(a, b); Assert.Equal(90, result); }

    }
}
