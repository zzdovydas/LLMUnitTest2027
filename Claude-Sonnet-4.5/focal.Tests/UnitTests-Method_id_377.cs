using Xunit;

namespace focal.Tests
{
    public class Method_id_377Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPowerZeroReturnsOne() { int result = Method_id_377.BySquaring(5, 0); Assert.Equal(1, result); }
[Fact] public void TestPowerOneReturnsBase() { int result = Method_id_377.BySquaring(7, 1); Assert.Equal(7, result); }
[Fact] public void TestPositiveBaseAndEvenPower() { int result = Method_id_377.BySquaring(2, 4); Assert.Equal(16, result); }
[Fact] public void TestPositiveBaseAndOddPower() { int result = Method_id_377.BySquaring(3, 3); Assert.Equal(27, result); }
[Fact] public void TestNegativePowerWithNonZeroBase() { int result = Method_id_377.BySquaring(2, -1); Assert.Equal(0, result); }
[Fact] public void TestNegativePowerWithBaseOne() { int result = Method_id_377.BySquaring(1, -5); Assert.Equal(1, result); }
[Fact] public void TestBaseZeroAndPowerZero() { int result = Method_id_377.BySquaring(0, 0); Assert.Equal(1, result); }
[Fact] public void TestBaseZeroAndPositivePower() { int result = Method_id_377.BySquaring(0, 3); Assert.Equal(0, result); }
[Fact] public void TestNegativeBaseAndEvenPower() { int result = Method_id_377.BySquaring(-2, 4); Assert.Equal(16, result); }
[Fact] public void TestNegativeBaseAndOddPower() { int result = Method_id_377.BySquaring(-2, 3); Assert.Equal(-8, result); }
[Fact] public void TestBaseOneAndLargePower() { int result = Method_id_377.BySquaring(1, 100); Assert.Equal(1, result); }
[Fact] public void TestLargeEvenPower() { int result = Method_id_377.BySquaring(2, 10); Assert.Equal(1024, result); }
[Fact] public void TestLargeOddPower() { int result = Method_id_377.BySquaring(2, 9); Assert.Equal(512, result); }
[Fact] public void TestNegativeBaseAndPowerOne() { int result = Method_id_377.BySquaring(-5, 1); Assert.Equal(-5, result); }
[Fact] public void TestNegativeBaseAndPowerZero() { int result = Method_id_377.BySquaring(-3, 0); Assert.Equal(1, result); }
[Fact] public void TestPowerTwoWithPositiveBase() { int result = Method_id_377.BySquaring(5, 2); Assert.Equal(25, result); }
[Fact] public void TestEvenPowerPath() { int result = Method_id_377.BySquaring(3, 6); Assert.Equal(729, result); }
[Fact] public void TestOddPowerGreaterThanOne() { int result = Method_id_377.BySquaring(4, 5); Assert.Equal(1024, result); }

    }
}
