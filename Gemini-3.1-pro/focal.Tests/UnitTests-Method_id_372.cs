using Xunit;

namespace focal.Tests
{
    public class Method_id_372Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullSrcNumberReturnsEmptyString() { string srcNumber = null; string srcBaseChars = "01"; string dstBaseChars = "0123456789"; int maxPrecision = 10; string result = Method_id_372.ConvertFraction(srcNumber, srcBaseChars, dstBaseChars, maxPrecision); Assert.Equal(string.Empty, result); }
[Fact] public void TestEmptySrcNumberReturnsEmptyString() { string srcNumber = ""; string srcBaseChars = "01"; string dstBaseChars = "0123456789"; int maxPrecision = 10; string result = Method_id_372.ConvertFraction(srcNumber, srcBaseChars, dstBaseChars, maxPrecision); Assert.Equal(string.Empty, result); }
[Fact] public void TestSrcBaseLengthOneThrowsException() { string srcNumber = "1"; string srcBaseChars = "0"; string dstBaseChars = "0123456789"; int maxPrecision = 10; var ex = Assert.Throws<Exception>(() => Method_id_372.ConvertFraction(srcNumber, srcBaseChars, dstBaseChars, maxPrecision)); Assert.Equal("Invalid source base length.", ex.Message); }
[Fact] public void TestDstBaseLengthOneThrowsException() { string srcNumber = "1"; string srcBaseChars = "01"; string dstBaseChars = "0"; int maxPrecision = 10; var ex = Assert.Throws<Exception>(() => Method_id_372.ConvertFraction(srcNumber, srcBaseChars, dstBaseChars, maxPrecision)); Assert.Equal("Invalid destination base length.", ex.Message); }
[Fact] public void TestConvertBase2ToBase10() { string srcNumber = "11"; string srcBaseChars = "01"; string dstBaseChars = "0123456789"; int maxPrecision = 10; string result = Method_id_372.ConvertFraction(srcNumber, srcBaseChars, dstBaseChars, maxPrecision); Assert.Equal("75", result); }
[Fact] public void TestConvertBase10ToBase2() { string srcNumber = "625"; string srcBaseChars = "0123456789"; string dstBaseChars = "01"; int maxPrecision = 10; string result = Method_id_372.ConvertFraction(srcNumber, srcBaseChars, dstBaseChars, maxPrecision); Assert.Equal("101", result); }
[Fact] public void TestMaxPrecisionLimitsOutput() { string srcNumber = "3"; string srcBaseChars = "0123456789"; string dstBaseChars = "01"; int maxPrecision = 3; string result = Method_id_372.ConvertFraction(srcNumber, srcBaseChars, dstBaseChars, maxPrecision); Assert.Equal("010", result); }
[Fact] public void TestZeroMaxPrecisionReturnsEmptyString() { string srcNumber = "5"; string srcBaseChars = "0123456789"; string dstBaseChars = "01"; int maxPrecision = 0; string result = Method_id_372.ConvertFraction(srcNumber, srcBaseChars, dstBaseChars, maxPrecision); Assert.Equal(string.Empty, result); }

    }
}
