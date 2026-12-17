using Xunit;

namespace focal.Tests
{
    public class Method_id_440Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCommonDivisorReturnsGreatest() { int result = Method_id_440.GCD(12, 18); Assert.Equal(6, result); }
[Fact] public void TestCoprimeNumbersReturnsOne() { int result = Method_id_440.GCD(7, 13); Assert.Equal(1, result); }
[Fact] public void TestEqualNumbersReturnsSameNumber() { int result = Method_id_440.GCD(5, 5); Assert.Equal(5, result); }
[Fact] public void TestSmallerNumberIsOneSkipsLoop() { int result = Method_id_440.GCD(1, 5); Assert.Equal(1, result); }
[Fact] public void TestZeroInputSkipsLoopReturnsOne() { int result = Method_id_440.GCD(0, 5); Assert.Equal(1, result); }
[Fact] public void TestFirstArgumentMultipleOfSecond() { int result = Method_id_440.GCD(10, 5); Assert.Equal(5, result); }
[Fact] public void TestConsecutiveDivisorsAfterMatch() { int result = Method_id_440.GCD(4, 8); Assert.Equal(4, result); }
[Fact] public void TestOnlyFirstDivisibleReturnsOne() { int result = Method_id_440.GCD(6, 5); Assert.Equal(1, result); }
[Fact] public void TestSecondNumberLargerCommonDivisorThree() { int result = Method_id_440.GCD(6, 9); Assert.Equal(3, result); }
[Fact] public void TestNegativeInputReturnsOne() { int result = Method_id_440.GCD(-4, 8); Assert.Equal(1, result); }

    }
}
