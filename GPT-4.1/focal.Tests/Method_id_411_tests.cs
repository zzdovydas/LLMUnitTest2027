using Xunit;

namespace focal.Tests
{
    public class Method_id_411Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestExactSubstringMatchReturnsSequentialIndices() { string s = "hello"; string sub = "hello"; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(new int[] {0,1,2,3,4}, result); }
[Fact] public void TestSubstringLettersScattered() { string s = "hxealxlox"; string sub = "halo"; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(new int[] {0,2,4,6}, result); }
[Fact] public void TestEmptySubstringReturnsEmptyArray() { string s = "abcde"; string sub = string.Empty; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(new int[0], result); }
[Fact] public void TestEmptySourceReturnsZeroesForSubstringLength() { string s = string.Empty; string sub = "abc"; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(new int[] {0,0,0}, result); }
[Fact] public void TestSubstringLongerThanSourceReturnsZeroes() { string s = "ab"; string sub = "abc"; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(new int[] {0,0,0}, result); }
[Fact] public void TestNoMatchReturnsDefaultIndices() { string s = "aaa"; string sub = "b"; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(new int[] {0}, result); }
[Fact] public void TestPartialMatchReturnsPartialArray() { string s = "ab"; string sub = "aaa"; int[] result = Method_id_411.GetSubstringIndices(s, sub); Assert.Equal(new int[] {0,0,0}, result); }

    }
}
