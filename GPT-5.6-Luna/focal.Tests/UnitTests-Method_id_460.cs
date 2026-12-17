using Xunit;

namespace focal.Tests
{
    public class Method_id_460Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEqualPositiveValuesReturnValue()
{
    int x = 9;
    int y = 9;
    int expected = 9;

    int actual = Method_id_460.Gcd(x, y);

    Assert.Equal(expected, actual);
}
[Fact]
void TestDifferentPositiveValuesReturnGreatestCommonFactor()
{
    int x = 12;
    int y = 8;
    int expected = 4;

    int actual = Method_id_460.Gcd(x, y);

    Assert.Equal(expected, actual);
}
[Fact]
void TestCoprimePositiveValuesReturnOne()
{
    int x = 14;
    int y = 25;
    int expected = 1;

    int actual = Method_id_460.Gcd(x, y);

    Assert.Equal(expected, actual);
}
[Fact]
void TestBothZeroValuesReturnZero()
{
    int x = 0;
    int y = 0;
    int expected = 0;

    int actual = Method_id_460.Gcd(x, y);

    Assert.Equal(expected, actual);
}
[Fact]
void TestZeroFirstAndPositiveSecondReturnZero()
{
    int x = 0;
    int y = 15;
    int expected = 0;

    int actual = Method_id_460.Gcd(x, y);

    Assert.Equal(expected, actual);
}
[Fact]
void TestPositiveFirstAndZeroSecondReturnZero()
{
    int x = 15;
    int y = 0;
    int expected = 0;

    int actual = Method_id_460.Gcd(x, y);

    Assert.Equal(expected, actual);
}
[Fact]
void TestNegativeValuesReturnMinimumValue()
{
    int x = -8;
    int y = -12;
    int expected = -12;

    int actual = Method_id_460.Gcd(x, y);

    Assert.Equal(expected, actual);
}
[Fact]
void TestMixedSignValuesReturnNegativeMinimumValue()
{
    int x = 5;
    int y = -3;
    int expected = -3;

    int actual = Method_id_460.Gcd(x, y);

    Assert.Equal(expected, actual);
}

    }
}
