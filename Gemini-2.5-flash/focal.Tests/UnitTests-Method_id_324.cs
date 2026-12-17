using Xunit;

namespace focal.Tests
{
    public class Method_id_324Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroAndZeroReturnsZero() { Method_id_324 instance = new Method_id_324(); int u = 0; int v = 0; int result = instance.FindGcd(u, v); Assert.Equal(0, result); }
[Fact] public void TestZeroUValueReturnsV() { Method_id_324 instance = new Method_id_324(); int u = 0; int v = 5; int result = instance.FindGcd(u, v); Assert.Equal(5, result); }
[Fact] public void TestZeroVValueReturnsU() { Method_id_324 instance = new Method_id_324(); int u = 7; int v = 0; int result = instance.FindGcd(u, v); Assert.Equal(7, result); }
[Fact] public void TestPositiveEvenNumbersWithCommonFactorTwo() { Method_id_324 instance = new Method_id_324(); int u = 12; int v = 18; int result = instance.FindGcd(u, v); Assert.Equal(6, result); }
[Fact] public void TestCoprimeOddNumbers() { Method_id_324 instance = new Method_id_324(); int u = 7; int v = 13; int result = instance.FindGcd(u, v); Assert.Equal(1, result); }
[Fact] public void TestOneEvenOneOdd() { Method_id_324 instance = new Method_id_324(); int u = 6; int v = 3; int result = instance.FindGcd(u, v); Assert.Equal(3, result); }
[Fact] public void TestNegativeUAndPositiveV() { Method_id_324 instance = new Method_id_324(); int u = -12; int v = 18; int result = instance.FindGcd(u, v); Assert.Equal(6, result); }
[Fact] public void TestPositiveUAndNegativeV() { Method_id_324 instance = new Method_id_324(); int u = 12; int v = -18; int result = instance.FindGcd(u, v); Assert.Equal(6, result); }
[Fact] public void TestNegativeUAndNegativeV() { Method_id_324 instance = new Method_id_324(); int u = -12; int v = -18; int result = instance.FindGcd(u, v); Assert.Equal(6, result); }
[Fact] public void TestUIsInitiallyGreaterThanV() { Method_id_324 instance = new Method_id_324(); int u = 10; int v = 5; int result = instance.FindGcd(u, v); Assert.Equal(5, result); }
[Fact] public void TestVIsInitiallyGreaterThanU() { Method_id_324 instance = new Method_id_324(); int u = 5; int v = 10; int result = instance.FindGcd(u, v); Assert.Equal(5, result); }
[Fact] public void TestIdenticalPositiveNumbers() { Method_id_324 instance = new Method_id_324(); int u = 7; int v = 7; int result = instance.FindGcd(u, v); Assert.Equal(7, result); }
[Fact] public void TestOneIsMultipleOfOther() { Method_id_324 instance = new Method_id_324(); int u = 5; int v = 15; int result = instance.FindGcd(u, v); Assert.Equal(5, result); }
[Fact] public void TestLargestPossibleIntValues() { Method_id_324 instance = new Method_id_324(); int u = int.MaxValue; int v = int.MaxValue; int result = instance.FindGcd(u, v); Assert.Equal(int.MaxValue, result); }
[Fact] public void TestOneAndOne() { Method_id_324 instance = new Method_id_324(); int u = 1; int v = 1; int result = instance.FindGcd(u, v); Assert.Equal(1, result); }
[Fact] public void TestUBecomesOddAfterShift() { Method_id_324 instance = new Method_id_324(); int u = 24; int v = 36; int result = instance.FindGcd(u, v); Assert.Equal(12, result); }
[Fact] public void TestVBecomesOddInsideDoWhile() { Method_id_324 instance = new Method_id_324(); int u = 9; int v = 12; int result = instance.FindGcd(u, v); Assert.Equal(3, result); }

    }
}
