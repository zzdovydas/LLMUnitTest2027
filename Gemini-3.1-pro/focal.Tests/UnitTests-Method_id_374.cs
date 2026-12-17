using Xunit;

namespace focal.Tests
{
    public class Method_id_374Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBIsZeroReturnsA() { int a = 5; int b = 0; int result = Method_id_374.Find(a, b); Assert.Equal(5, result); }
[Fact] public void TestAIsZeroReturnsB() { int a = 0; int b = 7; int result = Method_id_374.Find(a, b); Assert.Equal(7, result); }
[Fact] public void TestNegativeInputsReturnsPositiveGCD() { int a = -12; int b = -18; int result = Method_id_374.Find(a, b); Assert.Equal(6, result); }
[Fact] public void TestBothEvenReturnsCorrectGCD() { int a = 8; int b = 12; int result = Method_id_374.Find(a, b); Assert.Equal(4, result); }
[Fact] public void TestAEvenBOddReturnsCorrectGCD() { int a = 14; int b = 21; int result = Method_id_374.Find(a, b); Assert.Equal(7, result); }
[Fact] public void TestAOddBEvenReturnsCorrectGCD() { int a = 21; int b = 14; int result = Method_id_374.Find(a, b); Assert.Equal(7, result); }
[Fact] public void TestBothOddAGreaterThanBReturnsCorrectGCD() { int a = 27; int b = 9; int result = Method_id_374.Find(a, b); Assert.Equal(9, result); }
[Fact] public void TestBothOddALessThanBReturnsCorrectGCD() { int a = 9; int b = 27; int result = Method_id_374.Find(a, b); Assert.Equal(9, result); }
[Fact] public void TestNegativeAReturnsCorrectGCD() { int a = -15; int b = 5; int result = Method_id_374.Find(a, b); Assert.Equal(5, result); }
[Fact] public void TestNegativeBReturnsCorrectGCD() { int a = 5; int b = -15; int result = Method_id_374.Find(a, b); Assert.Equal(5, result); }

    }
}
