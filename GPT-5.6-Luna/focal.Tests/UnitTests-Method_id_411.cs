using Xunit;

namespace focal.Tests
{
    public class Method_id_411Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestMatchingCharactersReturnTheirIndices() { string s = "abcde"; string sub = "bd"; int[] expected = new int[] { 1, 3 }; int[] actual = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, actual); }
[Fact] void TestUnmatchedCharactersReturnDefaultIndices() { string s = "abc"; string sub = "z"; int[] expected = new int[] { 0 }; int[] actual = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, actual); }
[Fact] void TestEmptySubReturnsEmptyArray() { string s = "abc"; string sub = ""; int[] expected = new int[0]; int[] actual = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, actual); }
[Fact] void TestEmptySourceReturnsDefaultIndices() { string s = ""; string sub = "abc"; int[] expected = new int[] { 0, 0, 0 }; int[] actual = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, actual); }
[Fact] void TestSubLongerThanSourceReturnsMatchedAndDefaultIndices() { string s = "ab"; string sub = "abcd"; int[] expected = new int[] { 0, 1, 0, 0 }; int[] actual = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, actual); }
[Fact] void TestNullSourceThrowsNullReferenceException() { string s = null; string sub = "a"; Assert.Throws<System.NullReferenceException>(() => Method_id_411.GetSubstringIndices(s, sub)); }
[Fact] void TestNullSubThrowsNullReferenceException() { string s = "a"; string sub = null; Assert.Throws<System.NullReferenceException>(() => Method_id_411.GetSubstringIndices(s, sub)); }

    }
}
