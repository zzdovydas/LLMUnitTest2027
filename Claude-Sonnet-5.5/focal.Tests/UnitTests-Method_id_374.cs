using Xunit;

namespace focal.Tests
{
    public class Method_id_374Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBZeroReturnsA() { int a = 5; int b = 0; int result = Method_id_374.Find(a, b); Assert.Equal(5, result); }
[Fact] public void TestAZeroReturnsB() { int a = 0; int b = 7; int result = Method_id_374.Find(a, b); Assert.Equal(7, result); }
[Fact] public void TestNegativeAIsMadePositive() { int a = -4; int b = 6; int result = Method_id_374.Find(a, b); Assert.Equal(2, result); }
[Fact] public void TestNegativeBIsMadePositive() { int a = 4; int b = -6; int result = Method_id_374.Find(a, b); Assert.Equal(2, result); }
[Fact] public void TestBothEvenNumbers() { int a = 8; int b = 12; int result = Method_id_374.Find(a, b); Assert.Equal(4, result); }
[Fact] public void TestAEvenBOdd() { int a = 4; int b = 3; int result = Method_id_374.Find(a, b); Assert.Equal(1, result); }
[Fact] public void TestAOddBEven() { int a = 3; int b = 4; int result = Method_id_374.Find(a, b); Assert.Equal(1, result); }
[Fact] public void TestBothOddAGreaterThanB() { int a = 9; int b = 3; int result = Method_id_374.Find(a, b); Assert.Equal(3, result); }
[Fact] public void TestBothOddALessThanB() { int a = 3; int b = 9; int result = Method_id_374.Find(a, b); Assert.Equal(3, result); }
[Fact] public void TestBothOddEqualNumbers() { int a = 7; int b = 7; int result = Method_id_374.Find(a, b); Assert.Equal(7, result); }
[Fact] public void TestBothZeroReturnsZero() { int a = 0; int b = 0; int result = Method_id_374.Find(a, b); Assert.Equal(0, result); }

    }
}
