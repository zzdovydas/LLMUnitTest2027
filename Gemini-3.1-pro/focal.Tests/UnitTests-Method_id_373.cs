using Xunit;

namespace focal.Tests
{
    public class Method_id_373Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullSrcNumberReturnsEmpty() { string srcNumber = null; string srcBaseChars = "01"; string dstBaseChars = "0123456789"; string result = Method_id_373.ConvertWhole(srcNumber, srcBaseChars, dstBaseChars); Assert.Equal(string.Empty, result); }
[Fact] public void TestEmptySrcNumberReturnsEmpty() { string srcNumber = ""; string srcBaseChars = "01"; string dstBaseChars = "0123456789"; string result = Method_id_373.ConvertWhole(srcNumber, srcBaseChars, dstBaseChars); Assert.Equal(string.Empty, result); }
[Fact] public void TestZeroLengthSrcBaseThrowsException() { string srcNumber = "1"; string srcBaseChars = ""; string dstBaseChars = "01"; Action act = () => Method_id_373.ConvertWhole(srcNumber, srcBaseChars, dstBaseChars); Exception ex = Assert.Throws<Exception>(act); Assert.Equal("Invalid source base length.", ex.Message); }
[Fact] public void TestOneLengthDstBaseThrowsException() { string srcNumber = "1"; string srcBaseChars = "01"; string dstBaseChars = "0"; Action act = () => Method_id_373.ConvertWhole(srcNumber, srcBaseChars, dstBaseChars); Exception ex = Assert.Throws<Exception>(act); Assert.Equal("Invalid destination base length.", ex.Message); }
[Fact] public void TestBinaryToDecimalConversion() { string srcNumber = "1010"; string srcBaseChars = "01"; string dstBaseChars = "0123456789"; string result = Method_id_373.ConvertWhole(srcNumber, srcBaseChars, dstBaseChars); Assert.Equal("10", result); }
[Fact] public void TestDecimalToHexConversion() { string srcNumber = "255"; string srcBaseChars = "0123456789"; string dstBaseChars = "0123456789ABCDEF"; string result = Method_id_373.ConvertWhole(srcNumber, srcBaseChars, dstBaseChars); Assert.Equal("FF", result); }
[Fact] public void TestZeroValueReturnsEmptyString() { string srcNumber = "0"; string srcBaseChars = "0123456789"; string dstBaseChars = "0123456789"; string result = Method_id_373.ConvertWhole(srcNumber, srcBaseChars, dstBaseChars); Assert.Equal(string.Empty, result); }

    }
}
