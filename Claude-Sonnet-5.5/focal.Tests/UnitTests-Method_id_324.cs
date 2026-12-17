using Xunit;

namespace focal.Tests
{
    public class Method_id_324Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothZeroReturnsZero() { var obj = new Method_id_324(); var result = obj.FindGcd(0, 0); Assert.Equal(0, result); }
[Fact] public void TestUZeroReturnsV() { var obj = new Method_id_324(); var result = obj.FindGcd(0, 5); Assert.Equal(5, result); }
[Fact] public void TestVZeroReturnsU() { var obj = new Method_id_324(); var result = obj.FindGcd(7, 0); Assert.Equal(7, result); }
[Fact] public void TestBothNegativeReturnsPositiveGcd() { var obj = new Method_id_324(); var result = obj.FindGcd(-12, -18); Assert.Equal(6, result); }
[Fact] public void TestMixedSignReturnsPositiveGcd() { var obj = new Method_id_324(); var result = obj.FindGcd(-12, 18); Assert.Equal(6, result); }
[Fact] public void TestBothEvenRestoresShift() { var obj = new Method_id_324(); var result = obj.FindGcd(48, 36); Assert.Equal(12, result); }
[Fact] public void TestUEvenVOddReturnsOne() { var obj = new Method_id_324(); var result = obj.FindGcd(8, 15); Assert.Equal(1, result); }
[Fact] public void TestUGreaterThanVSwaps() { var obj = new Method_id_324(); var result = obj.FindGcd(21, 14); Assert.Equal(7, result); }
[Fact] public void TestUSmallerThanVNoSwap() { var obj = new Method_id_324(); var result = obj.FindGcd(3, 9); Assert.Equal(3, result); }
[Fact] public void TestEqualNumbersReturnsSame() { var obj = new Method_id_324(); var result = obj.FindGcd(10, 10); Assert.Equal(10, result); }
[Fact] public void TestCoprimeOddNumbersReturnsOne() { var obj = new Method_id_324(); var result = obj.FindGcd(17, 13); Assert.Equal(1, result); }
[Fact] public void TestVEvenAfterSubtractionRemovesFactorsOfTwo() { var obj = new Method_id_324(); var result = obj.FindGcd(9, 6); Assert.Equal(3, result); }

    }
}
