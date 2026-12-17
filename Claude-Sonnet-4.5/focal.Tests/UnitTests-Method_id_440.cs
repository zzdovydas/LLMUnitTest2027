using Xunit;

namespace focal.Tests
{
    public class Method_id_440Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGCDWithEqualNumbers() { int a = 12; int b = 12; int result = Method_id_440.GCD(a, b); Assert.Equal(12, result); }
[Fact] public void TestGCDWithCoprimeNumbers() { int a = 7; int b = 13; int result = Method_id_440.GCD(a, b); Assert.Equal(1, result); }
[Fact] public void TestGCDWithFirstNumberLarger() { int a = 48; int b = 18; int result = Method_id_440.GCD(a, b); Assert.Equal(6, result); }
[Fact] public void TestGCDWithSecondNumberLarger() { int a = 18; int b = 48; int result = Method_id_440.GCD(a, b); Assert.Equal(6, result); }
[Fact] public void TestGCDWithOneAsFirstNumber() { int a = 1; int b = 100; int result = Method_id_440.GCD(a, b); Assert.Equal(1, result); }
[Fact] public void TestGCDWithOneAsSecondNumber() { int a = 100; int b = 1; int result = Method_id_440.GCD(a, b); Assert.Equal(1, result); }
[Fact] public void TestGCDWithBothOnesReturnsOne() { int a = 1; int b = 1; int result = Method_id_440.GCD(a, b); Assert.Equal(1, result); }
[Fact] public void TestGCDWithSmallNumbers() { int a = 6; int b = 9; int result = Method_id_440.GCD(a, b); Assert.Equal(3, result); }
[Fact] public void TestGCDWithLargeNumbers() { int a = 100; int b = 50; int result = Method_id_440.GCD(a, b); Assert.Equal(50, result); }
[Fact] public void TestGCDWithOneNumberDivisibleByOther() { int a = 24; int b = 8; int result = Method_id_440.GCD(a, b); Assert.Equal(8, result); }
[Fact] public void TestGCDWithTwoAndFour() { int a = 2; int b = 4; int result = Method_id_440.GCD(a, b); Assert.Equal(2, result); }
[Fact] public void TestGCDWithPrimeNumbers() { int a = 11; int b = 17; int result = Method_id_440.GCD(a, b); Assert.Equal(1, result); }
[Fact] public void TestGCDWithMultiplesOfTwo() { int a = 16; int b = 24; int result = Method_id_440.GCD(a, b); Assert.Equal(8, result); }
[Fact] public void TestGCDWithTwoAndThree() { int a = 2; int b = 3; int result = Method_id_440.GCD(a, b); Assert.Equal(1, result); }
[Fact] public void TestGCDWithThreeAndSix() { int a = 3; int b = 6; int result = Method_id_440.GCD(a, b); Assert.Equal(3, result); }

    }
}
