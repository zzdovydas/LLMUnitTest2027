using Xunit;

namespace focal.Tests
{
    public class Method_id_502Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MultiplyWithZeroReturnsZero() { var instance = new Method_id_502(); var result = instance.Multiply(0, 0); Assert.Equal(0, result); }
[Fact] public void MultiplyZeroAndPositiveReturnsZero() { var instance = new Method_id_502(); var result = instance.Multiply(0, 5); Assert.Equal(0, result); }
[Fact] public void MultiplyPositiveAndZeroReturnsZero() { var instance = new Method_id_502(); var result = instance.Multiply(7, 0); Assert.Equal(0, result); }
[Fact] public void MultiplyTwoPositiveNumbersReturnsProduct() { var instance = new Method_id_502(); var result = instance.Multiply(6, 4); Assert.Equal(24, result); }
[Fact] public void MultiplyWithNegativeXReturnsNegativeProduct() { var instance = new Method_id_502(); var result = instance.Multiply(-3, 5); Assert.Equal(-15, result); }
[Fact] public void MultiplyWithNegativeYReturnsZeroDueToBitShiftLogic() { var instance = new Method_id_502(); var result = instance.Multiply(8, -7); Assert.Equal(0, result); }
[Fact] public void MultiplyNegativeXAndNegativeYReturnsZeroDueToBitShiftLogic() { var instance = new Method_id_502(); var result = instance.Multiply(-4, -3); Assert.Equal(0, result); }
[Fact] public void MultiplyOneAndPositiveNumberReturnsThatNumber() { var instance = new Method_id_502(); var result = instance.Multiply(1, 9); Assert.Equal(9, result); }
[Fact] public void MultiplyPositiveNumberAndOneReturnsThatNumber() { var instance = new Method_id_502(); var result = instance.Multiply(9, 1); Assert.Equal(9, result); }
[Fact] public void MultiplyWithLargeNumbersReturnsCorrectProduct() { var instance = new Method_id_502(); var result = instance.Multiply(12345, 678); Assert.Equal(12345 * 678, result); }
[Fact] public void MultiplyWithOddYHandlesOddBranch() { var instance = new Method_id_502(); var result = instance.Multiply(6, 3); Assert.Equal(18, result); }

    }
}
