using Xunit;

namespace focal.Tests
{
    public class Method_id_67Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNegativeOneReturnsOne() { var input = -1; var expected = 1; var actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] void TestMinimumIntegerReturnsOne() { var input = int.MinValue; var expected = 1; var actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] void TestZeroReturnsTen() { var input = 0; var expected = 10; var actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] void TestPositiveInputCalculatesPowerOfTen() { var input = 1; var expected = 100; var actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] void TestLargestNonOverflowingInputReturnsOneBillion() { var input = 8; var expected = 1000000000; var actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }
[Fact] void TestOverflowingInputUsesIntArithmetic() { var input = 9; var expected = 1410065408; var actual = Method_id_67.tenExponent(input); Assert.Equal(expected, actual); }

    }
}
