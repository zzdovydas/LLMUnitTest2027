using Xunit;

namespace focal.Tests
{
    public class Method_id_377Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestZeroPowerReturnsOne()
{
    var baseValue = 7;
    var power = 0;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(1, result);
}
[Fact]
void TestOnePowerReturnsBase()
{
    var baseValue = -7;
    var power = 1;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(-7, result);
}
[Fact]
void TestPositiveEvenPowerReturnsCorrectResult()
{
    var baseValue = 3;
    var power = 4;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(81, result);
}
[Fact]
void TestPositiveOddPowerReturnsCorrectResult()
{
    var baseValue = 2;
    var power = 5;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(32, result);
}
[Fact]
void TestNegativePowerWithUnitBaseReturnsOne()
{
    var baseValue = 1;
    var power = -4;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(1, result);
}
[Fact]
void TestNegativePowerWithNegativeUnitBaseReturnsNegativeOne()
{
    var baseValue = -1;
    var power = -3;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(-1, result);
}
[Fact]
void TestNegativePowerWithMagnitudeBaseReturnsZero()
{
    var baseValue = 2;
    var power = -5;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(0, result);
}
[Fact]
void TestNegativePowerWithZeroBaseThrowsDivideByZeroException()
{
    var baseValue = 0;
    var power = -1;

    var exception = Assert.Throws<System.DivideByZeroException>(() => Method_id_377.BySquaring(baseValue, power));

    Assert.NotNull(exception);
}
[Fact]
void TestZeroBaseAndZeroPowerReturnsOne()
{
    var baseValue = 0;
    var power = 0;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(1, result);
}
[Fact]
void TestZeroBaseAndPositiveOddPowerReturnsZero()
{
    var baseValue = 0;
    var power = 3;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(0, result);
}
[Fact]
void TestNegativeBaseAndOddPowerReturnsNegativeResult()
{
    var baseValue = -2;
    var power = 3;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(-8, result);
}
[Fact]
void TestNegativeBaseAndEvenPowerReturnsPositiveResult()
{
    var baseValue = -2;
    var power = 4;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(16, result);
}
[Fact]
void TestMinimumBaseWithOnePowerReturnsMinimumValue()
{
    var baseValue = int.MinValue;
    var power = 1;

    var result = Method_id_377.BySquaring(baseValue, power);

    Assert.Equal(int.MinValue, result);
},{

    }
}
