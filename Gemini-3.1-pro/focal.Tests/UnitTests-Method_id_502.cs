using Xunit;

namespace focal.Tests
{
    public class Method_id_502Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MultiplyPositiveOddYReturnsCorrectProduct() { var obj = new Method_id_502(); var result = obj.Multiply(5, 3); Assert.Equal(15, result); }
[Fact] public void MultiplyPositiveEvenYReturnsCorrectProduct() { var obj = new Method_id_502(); var result = obj.Multiply(7, 4); Assert.Equal(28, result); }
[Fact] public void MultiplyZeroYReturnsZero() { var obj = new Method_id_502(); var result = obj.Multiply(9, 0); Assert.Equal(0, result); }
[Fact] public void MultiplyNegativeYReturnsZero() { var obj = new Method_id_502(); var result = obj.Multiply(4, -5); Assert.Equal(0, result); }
[Fact] public void MultiplyNegativeXPositiveYReturnsCorrectProduct() { var obj = new Method_id_502(); var result = obj.Multiply(-6, 3); Assert.Equal(-18, result); }
[Fact] public void MultiplyZeroXReturnsZero() { var obj = new Method_id_502(); var result = obj.Multiply(0, 10); Assert.Equal(0, result); }

    }
}
