using Xunit;

namespace focal.Tests
{
    public class Method_id_460Tests
    {
        // Generated tests will be inserted below.
        [Theory][InlineData(12, 18, 6)][InlineData(10, 5, 5)][InlineData(5, 10, 5)][InlineData(7, 5, 1)][InlineData(7, 7, 7)][InlineData(1, 5, 1)][InlineData(5, 1, 1)][InlineData(1, 1, 1)][InlineData(24, 36, 12)]public void GcdPositiveNumbersReturnsCorrectResult(int x, int y, int expected){int actual;actual = Method_id_460.Gcd(x, y);Assert.Equal(expected, actual);}
[Theory][InlineData(0, 5, 0)][InlineData(5, 0, 0)][InlineData(0, 0, 0)]public void GcdWithZeroInputsReturnsZero(int x, int y, int expected){int actual;actual = Method_id_460.Gcd(x, y);Assert.Equal(expected, actual);}
[Theory][InlineData(-5, 10, -5)][InlineData(10, -5, -5)][InlineData(-6, -9, -9)][InlineData(-6, 0, -6)][InlineData(0, -6, -6)][InlineData(-1, -1, -1)][InlineData(-1, 5, -1)]public void GcdWithNegativeInputsReturnsMinimumAsPerImplementation(int x, int y, int expected){int actual;actual = Method_id_460.Gcd(x, y);Assert.Equal(expected, actual);}

    }
}
