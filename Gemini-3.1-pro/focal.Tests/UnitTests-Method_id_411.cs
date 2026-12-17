using Xunit;

namespace focal.Tests
{
    public class Method_id_411Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSubIsFullyFoundContiguous() { string s = "hello"; string sub = "el"; int[] expected = new int[] { 1, 2 }; int[] actual = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, actual); }
[Fact] public void TestSubIsFullyFoundNonContiguous() { string s = "abcde"; string sub = "ace"; int[] expected = new int[] { 0, 2, 4 }; int[] actual = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, actual); }
[Fact] public void TestSubIsPartiallyFound() { string s = "abc"; string sub = "ax"; int[] expected = new int[] { 0, 0 }; int[] actual = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyStringS() { string s = ""; string sub = "a"; int[] expected = new int[] { 0 }; int[] actual = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyStringSub() { string s = "abc"; string sub = ""; int[] expected = new int[0]; int[] actual = Method_id_411.GetSubstringIndices(s, sub); Assert.Empty(actual); }
[Fact] public void TestNullStringSubThrowsNullReferenceException() { string s = "a"; string sub = null; Assert.Throws<NullReferenceException>(() => Method_id_411.GetSubstringIndices(s, sub)); }
[Fact] public void TestNullStringSThrowsNullReferenceException() { string s = null; string sub = "a"; Assert.Throws<NullReferenceException>(() => Method_id_411.GetSubstringIndices(s, sub)); }

    }
}
