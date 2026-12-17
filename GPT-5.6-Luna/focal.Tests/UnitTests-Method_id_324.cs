using Xunit;

namespace focal.Tests
{
    public class Method_id_324Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestBothZeroReturnsZero() { var sut = new Method_id_324(); var actual = sut.FindGcd(0, 0); Assert.Equal(0, actual); }
[Fact] void TestFirstZeroReturnsSecondValue() { var sut = new Method_id_324(); var actual = sut.FindGcd(0, 24); Assert.Equal(24, actual); }
[Fact] void TestSecondZeroReturnsFirstValue() { var sut = new Method_id_324(); var actual = sut.FindGcd(24, 0); Assert.Equal(24, actual); }
[Fact] void TestEqualOddValuesReturnTheValue() { var sut = new Method_id_324(); var actual = sut.FindGcd(9, 9); Assert.Equal(9, actual); }
[Fact] void TestEqualEvenValuesRestoreCommonFactors() { var sut = new Method_id_324(); var actual = sut.FindGcd(16, 16); Assert.Equal(16, actual); }
[Fact] void TestCommonPowerOfTwoIsRestored() { var sut = new Method_id_324(); var actual = sut.FindGcd(24, 8); Assert.Equal(8, actual); }
[Fact] void TestEvenFirstValueRemovesItsFactorsOfTwo() { var sut = new Method_id_324(); var actual = sut.FindGcd(12, 18); Assert.Equal(6, actual); }
[Fact] void TestLargerFirstValueTriggersSwap() { var sut = new Method_id_324(); var actual = sut.FindGcd(18, 48); Assert.Equal(6, actual); }
[Fact] void TestCoprimeValuesReturnOne() { var sut = new Method_id_324(); var actual = sut.FindGcd(14, 25); Assert.Equal(1, actual); }
[Fact] void TestNegativeFirstValueIsNormalized() { var sut = new Method_id_324(); var actual = sut.FindGcd(-48, 18); Assert.Equal(6, actual); }
[Fact] void TestNegativeSecondValueIsNormalized() { var sut = new Method_id_324(); var actual = sut.FindGcd(48, -18); Assert.Equal(6, actual); }
[Fact] void TestBothNegativeValuesAreNormalized() { var sut = new Method_id_324(); var actual = sut.FindGcd(-48, -18); Assert.Equal(6, actual); }
[Fact] void TestMaximumEqualValuesReturnTheMaximum() { var sut = new Method_id_324(); var actual = sut.FindGcd(int.MaxValue, int.MaxValue); Assert.Equal(int.MaxValue, actual); }

    }
}
