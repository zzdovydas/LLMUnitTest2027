using Xunit;

namespace focal.Tests
{
    public class Method_id_502Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestZeroSecondOperandReturnsZero()
{
    var calculator = new Method_id_502();
    var result = calculator.Multiply(37, 0);
    Assert.Equal(0, result);
}
[Fact]
void TestNegativeSecondOperandReturnsZero()
{
    var calculator = new Method_id_502();
    var result = calculator.Multiply(12, -3);
    Assert.Equal(0, result);
}
[Fact]
void TestOneSecondOperandReturnsFirstOperand()
{
    var calculator = new Method_id_502();
    var result = calculator.Multiply(23, 1);
    Assert.Equal(23, result);
}
[Fact]
void TestEvenSecondOperandProcessesEvenAndOddBits()
{
    var calculator = new Method_id_502();
    var result = calculator.Multiply(3, 2);
    Assert.Equal(6, result);
}
[Fact]
void TestMultipleSetBitsAccumulateCorrectly()
{
    var calculator = new Method_id_502();
    var result = calculator.Multiply(7, 13);
    Assert.Equal(91, result);
}
[Fact]
void TestZeroFirstOperandReturnsZero()
{
    var calculator = new Method_id_502();
    var result = calculator.Multiply(0, 10);
    Assert.Equal(0, result);
}
[Fact]
void TestNegativeFirstOperandMultipliesCorrectly()
{
    var calculator = new Method_id_502();
    var result = calculator.Multiply(-7, 5);
    Assert.Equal(-35, result);
}
[Fact]
void TestMinimumFirstOperandWithOneReturnsMinimum()
{
    var calculator = new Method_id_502();
    var result = calculator.Multiply(int.MinValue, 1);
    Assert.Equal(int.MinValue, result);
}
[Fact]
void TestMaximumSecondOperandWithOneReturnsMaximum()
{
    var calculator = new Method_id_502();
    var result = calculator.Multiply(1, int.MaxValue);
    Assert.Equal(int.MaxValue, result);
}

    }
}
