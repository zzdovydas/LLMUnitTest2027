using Xunit;

namespace focal.Tests
{
    public class Method_id_460Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGcdWithTenAndFiveReturnsFive() { int x = 10; int y = 5; int expected = 5; int actual = Method_id_460.Gcd(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestGcdWithSevenAndThreeReturnsOne() { int x = 7; int y = 3; int expected = 1; int actual = Method_id_460.Gcd(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestGcdWithZeroAndZeroReturnsZero() { int x = 0; int y = 0; int expected = 0; int actual = Method_id_460.Gcd(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestGcdWithXLessThanYReturnsCorrectGcd() { int x = 8; int y = 12; int expected = 4; int actual = Method_id_460.Gcd(x, y); Assert.Equal(expected, actual); }

    }
}
