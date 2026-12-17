using Xunit;

namespace focal.Tests
{
    public class Method_id_296Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsZero() { string p_strInput = null; string expected = "0"; string actual = Method_id_296.GetWordCountOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyStringInputReturnsZero() { string p_strInput = ""; string expected = "0"; string actual = Method_id_296.GetWordCountOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestSingleWordReturnsOne() { string p_strInput = "word"; string expected = "1"; string actual = Method_id_296.GetWordCountOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestMultipleWordsSingleSpacesReturnsCorrectCount() { string p_strInput = "hello world"; string expected = "2"; string actual = Method_id_296.GetWordCountOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestMultipleSpacesBetweenWordsReturnsSegmentCount() { string p_strInput = "hello   world"; string expected = "4"; string actual = Method_id_296.GetWordCountOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestOnlySpacesReturnsOne() { string p_strInput = "   "; string expected = "1"; string actual = Method_id_296.GetWordCountOp(p_strInput); Assert.Equal(expected, actual); }

    }
}
