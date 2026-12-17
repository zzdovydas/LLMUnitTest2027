using Xunit;

namespace focal.Tests
{
    public class Method_id_374Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothZeroReturnsZero() { int result = Method_id_374.Find(0, 0); Assert.Equal(0, result); }
[Fact] public void TestFirstZeroReturnsSecond() { int result = Method_id_374.Find(0, 5); Assert.Equal(5, result); }
[Fact] public void TestSecondZeroReturnsFirst() { int result = Method_id_374.Find(5, 0); Assert.Equal(5, result); }
[Fact] public void TestBothEvenNumbers() { int result = Method_id_374.Find(12, 8); Assert.Equal(4, result); }
[Fact] public void TestFirstEvenSecondOdd() { int result = Method_id_374.Find(14, 7); Assert.Equal(7, result); }
[Fact] public void TestFirstOddSecondEven() { int result = Method_id_374.Find(9, 12); Assert.Equal(3, result); }
[Fact] public void TestBothOddFirstGreater() { int result = Method_id_374.Find(15, 9); Assert.Equal(3, result); }
[Fact] public void TestBothOddSecondGreater() { int result = Method_id_374.Find(9, 15); Assert.Equal(3, result); }
[Fact] public void TestBothOddEqual() { int result = Method_id_374.Find(7, 7); Assert.Equal(7, result); }
[Fact] public void TestNegativeFirstNumber() { int result = Method_id_374.Find(-12, 8); Assert.Equal(4, result); }
[Fact] public void TestNegativeSecondNumber() { int result = Method_id_374.Find(12, -8); Assert.Equal(4, result); }
[Fact] public void TestBothNegativeNumbers() { int result = Method_id_374.Find(-12, -8); Assert.Equal(4, result); }
[Fact] public void TestLargeNumbers() { int result = Method_id_374.Find(1071, 462); Assert.Equal(21, result); }
[Fact] public void TestPrimeNumbers() { int result = Method_id_374.Find(17, 19); Assert.Equal(1, result); }
[Fact] public void TestOneAndAnyNumber() { int result = Method_id_374.Find(1, 100); Assert.Equal(1, result); }
[Fact] public void TestPowerOfTwo() { int result = Method_id_374.Find(16, 64); Assert.Equal(16, result); }
[Fact] public void TestConsecutiveNumbers() { int result = Method_id_374.Find(5, 6); Assert.Equal(1, result); }
[Fact] public void TestMultiplesOfNumber() { int result = Method_id_374.Find(15, 25); Assert.Equal(5, result); }
[Fact] public void TestNegativeZero() { int result = Method_id_374.Find(-5, 0); Assert.Equal(5, result); }
[Fact] public void TestZeroNegative() { int result = Method_id_374.Find(0, -7); Assert.Equal(7, result); }

    }
}
