using Xunit;

namespace focal.Tests
{
    public class Method_id_66Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroExponentReturnsInput() { int x = 7; int y = 0; int expected = 7; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestExponentOneMultipliesInputByTen() { int x = 6; int y = 1; int expected = 60; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestExponentTwoExecutesLoopOnce() { int x = 4; int y = 2; int expected = 400; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestExponentGreaterThanTwoExecutesLoopMultipleTimes() { int x = 3; int y = 4; int expected = 30000; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestZeroInputReturnsZeroForPositiveExponent() { int x = 0; int y = 5; int expected = 0; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeInputIsScaledForPositiveExponent() { int x = -3; int y = 2; int expected = -300; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeExponentUsesSingleMultiplication() { int x = 8; int y = -2; int expected = 80; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }

    }
}
