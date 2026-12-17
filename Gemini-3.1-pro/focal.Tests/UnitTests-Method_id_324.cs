using Xunit;

namespace focal.Tests
{
    public class Method_id_324Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindGcdBothZeroReturnsZero() { var instance = new Method_id_324(); var result = instance.FindGcd(0, 0); Assert.Equal(0, result); }
[Fact] public void TestFindGcdUZeroReturnsV() { var instance = new Method_id_324(); var result = instance.FindGcd(0, 5); Assert.Equal(5, result); }
[Fact] public void TestFindGcdVZeroReturnsU() { var instance = new Method_id_324(); var result = instance.FindGcd(7, 0); Assert.Equal(7, result); }
[Fact] public void TestFindGcdBothNegativeReturnsPositiveGcd() { var instance = new Method_id_324(); var result = instance.FindGcd(-12, -18); Assert.Equal(6, result); }
[Fact] public void TestFindGcdUNegativeReturnsPositiveGcd() { var instance = new Method_id_324(); var result = instance.FindGcd(-12, 18); Assert.Equal(6, result); }
[Fact] public void TestFindGcdVNegativeReturnsPositiveGcd() { var instance = new Method_id_324(); var result = instance.FindGcd(12, -18); Assert.Equal(6, result); }
[Fact] public void TestFindGcdBothEvenReturnsCorrectGcdAndTestsShiftLogic() { var instance = new Method_id_324(); var result = instance.FindGcd(8, 12); Assert.Equal(4, result); }
[Fact] public void TestFindGcdUEvenVOddReturnsCorrectGcd() { var instance = new Method_id_324(); var result = instance.FindGcd(14, 21); Assert.Equal(7, result); }
[Fact] public void TestFindGcdUOddVEvenReturnsCorrectGcd() { var instance = new Method_id_324(); var result = instance.FindGcd(21, 14); Assert.Equal(7, result); }
[Fact] public void TestFindGcdUGreaterThanVTestsSwapCondition() { var instance = new Method_id_324(); var result = instance.FindGcd(27, 9); Assert.Equal(9, result); }
[Fact] public void TestFindGcdCoprimesReturnsOne() { var instance = new Method_id_324(); var result = instance.FindGcd(17, 19); Assert.Equal(1, result); }

    }
}
