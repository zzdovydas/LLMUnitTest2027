using Xunit;

namespace focal.Tests
{
    public class Method_id_435Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsEmptyString() { Method_id_435 instance = new Method_id_435(); long n = 0; string expected = ""; string actual = instance.GetBinaryFromDecimal(n); Assert.Equal(expected, actual); }
[Fact] public void TestOneReturnsOne() { Method_id_435 instance = new Method_id_435(); long n = 1; string expected = "1"; string actual = instance.GetBinaryFromDecimal(n); Assert.Equal(expected, actual); }
[Fact] public void TestTwoReturnsOneZero() { Method_id_435 instance = new Method_id_435(); long n = 2; string expected = "10"; string actual = instance.GetBinaryFromDecimal(n); Assert.Equal(expected, actual); }
[Fact] public void TestThreeReturnsOneOne() { Method_id_435 instance = new Method_id_435(); long n = 3; string expected = "11"; string actual = instance.GetBinaryFromDecimal(n); Assert.Equal(expected, actual); }
[Fact] public void TestTenReturnsOneZeroOneZero() { Method_id_435 instance = new Method_id_435(); long n = 10; string expected = "1010"; string actual = instance.GetBinaryFromDecimal(n); Assert.Equal(expected, actual); }
[Fact] public void TestFifteenReturnsFourOnes() { Method_id_435 instance = new Method_id_435(); long n = 15; string expected = "1111"; string actual = instance.GetBinaryFromDecimal(n); Assert.Equal(expected, actual); }
[Fact] public void TestLargeNumberReturnsCorrectBinary() { Method_id_435 instance = new Method_id_435(); long n = 12345; string expected = "11000000111001"; string actual = instance.GetBinaryFromDecimal(n); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeNumberReturnsEmptyString() { Method_id_435 instance = new Method_id_435(); long n = -5; string expected = ""; string actual = instance.GetBinaryFromDecimal(n); Assert.Equal(expected, actual); }
[Fact] public void TestLongMaxValueReturnsCorrectBinary() { Method_id_435 instance = new Method_id_435(); long n = 9223372036854775807L; string expected = "111111111111111111111111111111111111111111111111111111111111111"; string actual = instance.GetBinaryFromDecimal(n); Assert.Equal(expected, actual); }

    }
}
