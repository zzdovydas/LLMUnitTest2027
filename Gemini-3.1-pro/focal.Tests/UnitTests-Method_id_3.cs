using Xunit;

namespace focal.Tests
{
    public class Method_id_3Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestCalculateAdditionReturnsCorrectSum()
{
    var method = new Method_id_3();
    var result = method.calculate("+", "2", "3");
    Assert.Equal("5", result);
}
[Fact]
public void TestCalculateSubtractionReturnsCorrectDifference()
{
    var method = new Method_id_3();
    var result = method.calculate("-", "5", "3");
    Assert.Equal("2", result);
}
[Fact]
public void TestCalculateMultiplicationReturnsCorrectProduct()
{
    var method = new Method_id_3();
    var result = method.calculate("X", "2", "3");
    Assert.Equal("6", result);
}
[Fact]
public void TestCalculateDivisionByZeroReturnsE()
{
    var method = new Method_id_3();
    var result = method.calculate("Ã·", "5", "0");
    Assert.Equal("E", result);
}
[Fact]
public void TestCalculateDivisionNormalReturnsFormattedResult()
{
    var method = new Method_id_3();
    var result = method.calculate("Ã·", "6", "3", 8);
    Assert.Equal((2.0).ToString("N6"), result);
}
[Fact]
public void TestCalculateDivisionIntegerPartExceedsMaxSizeReturnsE()
{
    var method = new Method_id_3();
    var result = method.calculate("Ã·", "100", "1", 2);
    Assert.Equal("E", result);
}
[Fact]
public void TestCalculateModuloReturnsE()
{
    var method = new Method_id_3();
    var result = method.calculate("%", "5", "2");
    Assert.Equal("E", result);
}
[Fact]
public void TestCalculateUnknownOperatorReturnsE()
{
    var method = new Method_id_3();
    var result = method.calculate("^", "5", "2");
    Assert.Equal("E", result);
}

    }
}
