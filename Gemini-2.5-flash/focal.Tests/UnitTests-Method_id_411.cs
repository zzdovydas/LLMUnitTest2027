using Xunit;

namespace focal.Tests
{
    public class Method_id_411Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullSThrowsNullReferenceException() { string s = null; string sub = "a"; Assert.Throws<NullReferenceException>(() => Method_id_411.GetSubstringIndices(s, sub)); }
[Fact] public void TestNullSubThrowsNullReferenceException() { string s = "a"; string sub = null; Assert.Throws<NullReferenceException>(() => Method_id_411.GetSubstringIndices(s, sub)); }
[Fact] public void TestEmptySReturnsArrayOfZeros() { string s = ""; string sub = "abc"; int[] expected = new int[] { 0, 0, 0 }; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestEmptySubReturnsEmptyArray() { string s = "abc"; string sub = ""; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Empty(result); }
[Fact] public void TestBothEmptyReturnsEmptyArray() { string s = ""; string sub = ""; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Empty(result); }
[Fact] public void TestNoMatchReturnsArrayOfZeros() { string s = "hello"; string sub = "xyz"; int[] expected = new int[] { 0, 0, 0 }; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestPartialMatchReturnsCorrectIndicesAndZeros() { string s = "programming"; string sub = "progx"; int[] expected = new int[] { 0, 1, 2, 3, 0 }; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestFullMatchWithRepeatedCharsInSub() { string s = "banana"; string sub = "ana"; int[] expected = new int[] { 1, 2, 3 }; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestSubLongerThanSReturnsPartialMatches() { string s = "abc"; string sub = "abcdef"; int[] expected = new int[] { 0, 1, 2, 0, 0, 0 }; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestNoMatchDueToCaseSensitivity() { string s = "Hello World"; string sub = "hello"; int[] expected = new int[] { 0, 0, 0, 0, 0 }; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestNonConsecutiveCharactersInS() { string s = "axbyc"; string sub = "abc"; int[] expected = new int[] { 0, 2, 4 }; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(expected, result); }

    }
}
