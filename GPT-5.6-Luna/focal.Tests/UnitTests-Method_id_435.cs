using Xunit;

namespace focal.Tests
{
    public class Method_id_435Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroReturnsEmptyString() { var sut = new Method_id_435(); var result = sut.GetBinaryFromDecimal(0L); Assert.Equal(string.Empty, result); }
[Fact] void TestNegativeValueReturnsEmptyString() { var sut = new Method_id_435(); var result = sut.GetBinaryFromDecimal(-1L); Assert.Equal(string.Empty, result); }
[Fact] void TestMinimumLongValueReturnsEmptyString() { var sut = new Method_id_435(); var result = sut.GetBinaryFromDecimal(long.MinValue); Assert.Equal(string.Empty, result); }
[Fact] void TestOneReturnsOne() { var sut = new Method_id_435(); var result = sut.GetBinaryFromDecimal(1L); Assert.Equal("1", result); }
[Fact] void TestTwoReturnsTen() { var sut = new Method_id_435(); var result = sut.GetBinaryFromDecimal(2L); Assert.Equal("10", result); }
[Fact] void TestMixedBitsReturnCorrectBinaryValue() { var sut = new Method_id_435(); var result = sut.GetBinaryFromDecimal(13L); Assert.Equal("1101", result); }
[Fact] void TestMaximumLongValueReturnsSixtyThreeOnes() { var sut = new Method_id_435(); var result = sut.GetBinaryFromDecimal(long.MaxValue); Assert.Equal(new string('1', 63), result); }

    }
}
