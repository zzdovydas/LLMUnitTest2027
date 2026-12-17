using Xunit;

namespace focal.Tests
{
    public class Method_id_460Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBothPositiveNumbersReturnCorrectGcd() { int x = 12; int y = 8; int result = Method_id_460.Gcd(x, y); Assert.Equal(4, result); }
[Fact] internal void TestCoprimNumbersReturnOne() { int x = 7; int y = 13; int result = Method_id_460.Gcd(x, y); Assert.Equal(1, result); }
[Fact] internal void TestIdenticalNumbersReturnSameNumber() { int x = 15; int y = 15; int result = Method_id_460.Gcd(x, y); Assert.Equal(15, result); }
[Fact] internal void TestOneIsMinimumReturnsOne() { int x = 1; int y = 100; int result = Method_id_460.Gcd(x, y); Assert.Equal(1, result); }
[Fact] internal void TestZeroAndPositiveNumberReturnZero() { int x = 0; int y = 5; int result = Method_id_460.Gcd(x, y); Assert.Equal(0, result); }
[Fact] internal void TestBothZeroReturnZero() { int x = 0; int y = 0; int result = Method_id_460.Gcd(x, y); Assert.Equal(0, result); }
[Fact] internal void TestFirstNumberSmallerThanSecond() { int x = 5; int y = 20; int result = Method_id_460.Gcd(x, y); Assert.Equal(5, result); }
[Fact] internal void TestFirstNumberLargerThanSecond() { int x = 20; int y = 5; int result = Method_id_460.Gcd(x, y); Assert.Equal(5, result); }
[Fact] internal void TestLargeNumbersReturnCorrectGcd() { int x = 48; int y = 18; int result = Method_id_460.Gcd(x, y); Assert.Equal(6, result); }
[Fact] internal void TestPrimeAndCompositeNumbers() { int x = 17; int y = 51; int result = Method_id_460.Gcd(x, y); Assert.Equal(17, result); }

    }
}
