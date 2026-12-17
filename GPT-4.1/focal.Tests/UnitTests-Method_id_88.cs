using Xunit;

namespace focal.Tests
{
    public class Method_id_88Tests
    {
        // Generated tests will be inserted below.
        [Theory]
[InlineData(123.456789, 3, "123.456")]
[InlineData(12.3, 4, "12.3000")]
[InlineData(-45.67, 1, "-45.6")]
[InlineData(0.0, 2, "0.00")]
[InlineData(1.0, 0, "1")]
[InlineData(987, 2, "987")]
public void TestDoubleToStringVariousCases(double number, int precision, string expected) 
{
    var result = Method_id_88.doubleToString(number, precision);
    Assert.Equal(expected, result);
}
[Fact]
public void TestDoubleToStringNoDecimalPoint() 
{
    double number = 12345;
    int precision = 5;
    var result = Method_id_88.doubleToString(number, precision);
    Assert.Equal("12345", result);
}
[Fact]
public void TestDoubleToStringShorterFractionThanPrecision() 
{
    double number = 1.2;
    int precision = 3;
    var result = Method_id_88.doubleToString(number, precision);
    Assert.Equal("1.200", result);
}
[Fact]
public void TestDoubleToStringWithComma() 
{
    var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
    try {
        System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("fr-FR");
        double number = 12.34; 
        int precision = 2;
        var result = Method_id_88.doubleToString(number, precision);
        Assert.Contains(",", result);
    } finally {
        System.Globalization.CultureInfo.CurrentCulture = originalCulture;
    }
}

    }
}
