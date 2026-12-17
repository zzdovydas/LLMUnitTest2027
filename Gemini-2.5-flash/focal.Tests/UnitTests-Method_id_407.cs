using Xunit;

namespace focal.Tests
{
    public class Method_id_407Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCountGapsEmptyStringReturnsZero() { string s = ""; int expected = 0; int actual = Method_id_407.CountGaps(s); Assert.Equal(expected, actual); }
[Fact] public void TestCountGapsNoGapsReturnsZero() { string s = "abcde"; int expected = 0; int actual = Method_id_407.CountGaps(s); Assert.Equal(expected, actual); }
[Fact] public void TestCountGapsSingleHyphenReturnsOne() { string s = "-"; int expected = 1; int actual = Method_id_407.CountGaps(s); Assert.Equal(expected, actual); }
[Fact] public void TestCountGapsMultipleSingleHyphensReturnsCorrectCount() { string s = "-a-b-c-d"; int expected = 4; int actual = Method_id_407.CountGaps(s); Assert.Equal(expected, actual); }
[Fact] public void TestCountGapsLongSequenceOfHyphensReturnsOne() { string s = "------"; int expected = 1; int actual = Method_id_407.CountGaps(s); Assert.Equal(expected, actual); }
[Fact] public void TestCountGapsMultipleLongSequencesReturnsCorrectCount() { string s = "--a---b----c"; int expected = 3; int actual = Method_id_407.CountGaps(s); Assert.Equal(expected, actual); }
[Fact] public void TestCountGapsStartsAndEndsWithHyphensReturnsCorrectCount() { string s = "-a-b-"; int expected = 3; int actual = Method_id_407.CountGaps(s); Assert.Equal(expected, actual); }
[Fact] public void TestCountGapsMixedContentReturnsCorrectCount() { string s = "abc-def--ghi---jkl"; int expected = 3; int actual = Method_id_407.CountGaps(s); Assert.Equal(expected, actual); }
[Fact] public void TestCountGapsNullStringThrowsNullReferenceException() { string s = null; Assert.Throws<System.NullReferenceException>(() => Method_id_407.CountGaps(s)); }
[Fact] public void TestCountGapsStringWithOnlyNonHyphenCharactersReturnsZero() { string s = "qwerty"; int expected = 0; int actual = Method_id_407.CountGaps(s); Assert.Equal(expected, actual); }

    }
}
