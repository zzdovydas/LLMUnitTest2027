using Xunit;

namespace focal.Tests
{
    public class Method_id_377Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPowerZeroReturnsOne() { int result = Method_id_377.BySquaring(5, 0); Assert.Equal(1, result); }
[Fact] public void TestPowerOneReturnsBase() { int result = Method_id_377.BySquaring(7, 1); Assert.Equal(7, result); }
[Fact] public void TestEvenPowerReturnsCorrectValue() { int result = Method_id_377.BySquaring(3, 2); Assert.Equal(9, result); }
[Fact] public void TestEvenPowerFourReturnsCorrectValue() { int result = Method_id_377.BySquaring(2, 4); Assert.Equal(16, result); }
[Fact] public void TestOddPowerThreeReturnsCorrectValue() { int result = Method_id_377.BySquaring(2, 3); Assert.Equal(8, result); }
[Fact] public void TestOddPowerFiveReturnsCorrectValue() { int result = Method_id_377.BySquaring(2, 5); Assert.Equal(32, result); }
[Fact] public void TestEvenPowerTenReturnsCorrectValue() { int result = Method_id_377.BySquaring(2, 10); Assert.Equal(1024, result); }
[Fact] public void TestNegativePowerWithBaseOneReturnsOne() { int result = Method_id_377.BySquaring(1, -3); Assert.Equal(1, result); }
[Fact] public void TestNegativePowerWithBaseMinusOneOddPowerReturnsMinusOne() { int result = Method_id_377.BySquaring(-1, -3); Assert.Equal(-1, result); }
[Fact] public void TestNegativePowerWithBaseTwoReturnsZeroDueToIntegerDivision() { int result = Method_id_377.BySquaring(2, -2); Assert.Equal(0, result); }
[Fact] public void TestNegativePowerWithZeroBaseThrowsDivideByZeroException() { Assert.Throws<DivideByZeroException>(() => Method_id_377.BySquaring(0, -1)); }
[Fact] public void TestZeroBaseWithPositivePowerReturnsZero() { int result = Method_id_377.BySquaring(0, 5); Assert.Equal(0, result); }
[Fact] public void TestNegativeBaseOddPowerReturnsNegative() { int result = Method_id_377.BySquaring(-2, 3); Assert.Equal(-8, result); }

    }
}
