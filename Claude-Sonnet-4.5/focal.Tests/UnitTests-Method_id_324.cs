using Xunit;

namespace focal.Tests
{
    public class Method_id_324Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBothZeroReturnsZero() { var instance = new Method_id_324(); var result = instance.FindGcd(0, 0); Assert.Equal(0, result); }
[Fact] internal void TestFirstZeroReturnsSecond() { var instance = new Method_id_324(); var result = instance.FindGcd(0, 5); Assert.Equal(5, result); }
[Fact] internal void TestSecondZeroReturnsFirst() { var instance = new Method_id_324(); var result = instance.FindGcd(10, 0); Assert.Equal(10, result); }
[Fact] internal void TestBothPositiveCoprimeNumbers() { var instance = new Method_id_324(); var result = instance.FindGcd(17, 19); Assert.Equal(1, result); }
[Fact] internal void TestBothPositiveWithCommonFactor() { var instance = new Method_id_324(); var result = instance.FindGcd(48, 18); Assert.Equal(6, result); }
[Fact] internal void TestBothNegativeNumbers() { var instance = new Method_id_324(); var result = instance.FindGcd(-48, -18); Assert.Equal(6, result); }
[Fact] internal void TestFirstNegativeSecondPositive() { var instance = new Method_id_324(); var result = instance.FindGcd(-48, 18); Assert.Equal(6, result); }
[Fact] internal void TestFirstPositiveSecondNegative() { var instance = new Method_id_324(); var result = instance.FindGcd(48, -18); Assert.Equal(6, result); }
[Fact] internal void TestBothEvenNumbers() { var instance = new Method_id_324(); var result = instance.FindGcd(16, 24); Assert.Equal(8, result); }
[Fact] internal void TestBothOddNumbers() { var instance = new Method_id_324(); var result = instance.FindGcd(15, 25); Assert.Equal(5, result); }
[Fact] internal void TestOneEvenOneOdd() { var instance = new Method_id_324(); var result = instance.FindGcd(14, 21); Assert.Equal(7, result); }
[Fact] internal void TestFirstGreaterThanSecond() { var instance = new Method_id_324(); var result = instance.FindGcd(100, 50); Assert.Equal(50, result); }
[Fact] internal void TestSecondGreaterThanFirst() { var instance = new Method_id_324(); var result = instance.FindGcd(50, 100); Assert.Equal(50, result); }
[Fact] internal void TestIdenticalNumbers() { var instance = new Method_id_324(); var result = instance.FindGcd(42, 42); Assert.Equal(42, result); }
[Fact] internal void TestLargeNumbers() { var instance = new Method_id_324(); var result = instance.FindGcd(1071, 462); Assert.Equal(21, result); }
[Fact] internal void TestPowerOfTwo() { var instance = new Method_id_324(); var result = instance.FindGcd(64, 128); Assert.Equal(64, result); }
[Fact] internal void TestOneIsOne() { var instance = new Method_id_324(); var result = instance.FindGcd(1, 100); Assert.Equal(1, result); }
[Fact] internal void TestBothAreOne() { var instance = new Method_id_324(); var result = instance.FindGcd(1, 1); Assert.Equal(1, result); }
[Fact] internal void TestMultipleShiftsRequired() { var instance = new Method_id_324(); var result = instance.FindGcd(32, 64); Assert.Equal(32, result); }
[Fact] internal void TestFirstZeroSecondNegative() { var instance = new Method_id_324(); var result = instance.FindGcd(0, -7); Assert.Equal(7, result); }

    }
}
