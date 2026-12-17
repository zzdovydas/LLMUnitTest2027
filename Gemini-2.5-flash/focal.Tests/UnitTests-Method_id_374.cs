using Xunit;

namespace focal.Tests
{
    public class Method_id_374Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindWithBIsZeroReturnsA() { int a = 5; int b = 0; int expected = 5; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithAIsZeroReturnsB() { int a = 0; int b = 7; int expected = 7; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithBothZeroReturnsZero() { int a = 0; int b = 0; int expected = 0; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithANegativeReturnsCorrectGCD() { int a = -6; int b = 9; int expected = 3; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithBNegativeReturnsCorrectGCD() { int a = 6; int b = -9; int expected = 3; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithBothNegativeReturnsCorrectGCD() { int a = -12; int b = -18; int expected = 6; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithBothEvenReturnsCorrectGCD() { int a = 12; int b = 18; int expected = 6; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithAEvenBOddReturnsCorrectGCD() { int a = 20; int b = 15; int expected = 5; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithAOddBEvenReturnsCorrectGCD() { int a = 15; int b = 20; int expected = 5; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithBothOddAGreaterThanOrEqualBReturnsCorrectGCD() { int a = 21; int b = 14; int expected = 7; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithBothOddALessThanBReturnsCorrectGCD() { int a = 14; int b = 21; int expected = 7; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithCoPrimeNumbersReturnsOne() { int a = 17; int b = 23; int expected = 1; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindWithEqualNumbersReturnsNumberItself() { int a = 7; int b = 7; int expected = 7; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }
[Fact] public void FindLargeNumbersReturnsCorrectGCD() { int a = 123456; int b = 7890; int expected = 6; int actual = Method_id_374.Find(a, b); Assert.Equal(expected, actual); }

    }
}
