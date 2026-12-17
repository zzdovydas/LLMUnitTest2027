using Xunit;

namespace focal.Tests
{
    public class Method_id_439Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLCMOfCoPrimesReturnsProduct() { var result = Method_id_439.LCM(4, 5); Assert.Equal(20, result); }
[Fact] public void TestLCMOfSameNumbersReturnsSameNumber() { var result = Method_id_439.LCM(7, 7); Assert.Equal(7, result); }
[Fact] public void TestLCMWhenOneIsMultipleOfOther() { var result = Method_id_439.LCM(3, 9); Assert.Equal(9, result); }
[Fact] public void TestLCMWithOneReturnsOther() { var result = Method_id_439.LCM(1, 15); Assert.Equal(15, result); }
[Fact] public void TestLCMWithZeroReturnsZero() { var result = Method_id_439.LCM(0, 10); Assert.Equal(0, result); }
[Fact] public void TestLCMBothZeroReturnsZero() { var result = Method_id_439.LCM(0, 0); Assert.Equal(0, result); }
[Fact] public void TestLCMWithNegativeNumbers() { var result = Method_id_439.LCM(-4, 6); Assert.Equal(-12, result); }
[Fact] public void TestLCMWithBothNegativeNumbers() { var result = Method_id_439.LCM(-4, -6); Assert.Equal(-12, result); }
[Fact] public void TestLCMWithNegativeAndZero() { var result = Method_id_439.LCM(-7, 0); Assert.Equal(0, result); }

    }
}
