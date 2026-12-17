using Xunit;

namespace focal.Tests
{
    public class Method_id_501Tests
    {
        // Generated tests will be inserted below.
        class MethodId501Tests
{
    [Fact]
    void TestZeroReturnsOne()
    {
        var method = new Method_id_501();
        var input = 0;
        var result = method.Add(input);
        Assert.Equal(1, result);
    }

    [Fact]
    void TestOneReturnsTwo()
    {
        var method = new Method_id_501();
        var input = 1;
        var result = method.Add(input);
        Assert.Equal(2, result);
    }

    [Fact]
    void TestMultipleTrailingOnesReturnsNextPowerOfTwo()
    {
        var method = new Method_id_501();
        var input = 7;
        var result = method.Add(input);
        Assert.Equal(8, result);
    }

    [Fact]
    void TestEvenNegativeNumberReturnsNextNumber()
    {
        var method = new Method_id_501();
        var input = -2;
        var result = method.Add(input);
        Assert.Equal(-1, result);
    }

    [Fact]
    void TestNegativeNumberWithMultipleTrailingOnesReturnsNextNumber()
    {
        var method = new Method_id_501();
        var input = -5;
        var result = method.Add(input);
        Assert.Equal(-4, result);
    }

    [Fact]
    void TestMinusOneReturnsZero()
    {
        var method = new Method_id_501();
        var input = -1;
        var result = method.Add(input);
        Assert.Equal(0, result);
    }

    [Fact]
    void TestIntMaxValueWrapsToIntMinValue()
    {
        var method = new Method_id_501();
        var input = int.MaxValue;
        var result = method.Add(input);
        Assert.Equal(int.MinValue, result);
    }

    [Fact]
    void TestIntMinValueReturnsIntMinValuePlusOne()
    {
        var method = new Method_id_501();
        var input = int.MinValue;
        var result = method.Add(input);
        Assert.Equal(-2147483647, result);
    }
}

    }
}
