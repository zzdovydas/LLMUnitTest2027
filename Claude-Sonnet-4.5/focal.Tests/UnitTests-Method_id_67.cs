using Xunit;

namespace focal.Tests
{
    public class Method_id_67Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestZeroInputReturnsExpectedValue() { int input = 0; int expected = 100; int actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] internal void TestPositiveInputReturnsCorrectPowerOfTen() { int input = 3; int expected = 10000; int actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] internal void TestInputOneReturnsHundred() { int input = 1; int expected = 100; int actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] internal void TestInputTwoReturnsThousand() { int input = 2; int expected = 1000; int actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] internal void TestNegativeInputReturnsOne() { int input = -1; int expected = 1; int actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] internal void TestLargePositiveInput() { int input = 5; int expected = 1000000; int actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] internal void TestNegativeTwoReturnsOne() { int input = -2; int expected = 1; int actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] internal void TestLoopIteratesCorrectNumberOfTimes() { int input = 4; int expected = 100000; int actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }

    }
}
