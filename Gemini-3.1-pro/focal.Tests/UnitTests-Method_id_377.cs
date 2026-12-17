using Xunit;

namespace focal.Tests
{
    public class Method_id_377Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPowerZeroReturnsOne() { int @base = 5; int power = 0; int result = Method_id_377.BySquaring(@base, power); Assert.Equal(1, result); }
[Fact] public void TestPowerOneReturnsBase() { int @base = 5; int power = 1; int result = Method_id_377.BySquaring(@base, power); Assert.Equal(5, result); }
[Fact] public void TestEvenPowerReturnsCorrectResult() { int @base = 3; int power = 4; int result = Method_id_377.BySquaring(@base, power); Assert.Equal(81, result); }
[Fact] public void TestOddPowerReturnsCorrectResult() { int @base = 2; int power = 5; int result = Method_id_377.BySquaring(@base, power); Assert.Equal(32, result); }
[Fact] public void TestNegativePowerPositiveBaseReturnsZero() { int @base = 2; int power = -2; int result = Method_id_377.BySquaring(@base, power); Assert.Equal(0, result); }
[Fact] public void TestNegativePowerBaseOneReturnsOne() { int @base = 1; int power = -5; int result = Method_id_377.BySquaring(@base, power); Assert.Equal(1, result); }
[Fact] public void TestNegativePowerBaseMinusOneReturnsCorrectResult() { int @base = -1; int power = -3; int result = Method_id_377.BySquaring(@base, power); Assert.Equal(-1, result); }
[Fact] public void TestNegativePowerBaseZeroThrowsDivideByZeroException() { int @base = 0; int power = -1; Assert.Throws<DivideByZeroException>(() => Method_id_377.BySquaring(@base, power)); }

    }
}
