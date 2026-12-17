using Xunit;

namespace focal.Tests
{
    public class Method_id_377Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BySquaringPowerZeroReturnsOne() { var result = Method_id_377.BySquaring(5, 0); Assert.Equal(1, result); }
[Fact] public void BySquaringPowerOneReturnsBase() { var result = Method_id_377.BySquaring(7, 1); Assert.Equal(7, result); }
[Fact] public void BySquaringPositivePowerEven() { var result = Method_id_377.BySquaring(2, 4); Assert.Equal(16, result); }
[Fact] public void BySquaringPositivePowerOdd() { var result = Method_id_377.BySquaring(2, 5); Assert.Equal(32, result); }
[Fact] public void BySquaringNegativePowerReturnsZeroWhenBaseNotOne() { var result = Method_id_377.BySquaring(2, -2); Assert.Equal(0, result); }
[Fact] public void BySquaringNegativePowerReturnsOneWhenBaseOne() { var result = Method_id_377.BySquaring(1, -3); Assert.Equal(1, result); }
[Fact] public void BySquaringNegativePowerMinusOneWithBaseMinusOne() { var result = Method_id_377.BySquaring(-1, -1); Assert.Equal(-1, result); }
[Fact] public void BySquaringInputBaseZeroAndPositivePower() { var result = Method_id_377.BySquaring(0, 3); Assert.Equal(0, result); }
[Fact] public void BySquaringInputBaseZeroAndZeroPower() { var result = Method_id_377.BySquaring(0, 0); Assert.Equal(1, result); }
[Fact] public void BySquaringNegativePowerBaseZeroThrowsDivideByZeroException() { Assert.Throws<DivideByZeroException>(() => Method_id_377.BySquaring(0, -2)); }

    }
}
