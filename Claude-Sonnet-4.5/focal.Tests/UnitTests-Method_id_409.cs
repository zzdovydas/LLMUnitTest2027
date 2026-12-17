using Xunit;

namespace focal.Tests
{
    public class Method_id_409Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSubstringFoundOnce() { string s = "hello world"; string sub = "world"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Single(result); Assert.Equal(6, result[0]); }
[Fact] internal void TestSubstringFoundMultipleTimes() { string s = "abcabcabc"; string sub = "abc"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(3, result.Length); Assert.Equal(0, result[0]); Assert.Equal(3, result[1]); Assert.Equal(6, result[2]); }
[Fact] internal void TestSubstringNotFound() { string s = "hello world"; string sub = "xyz"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Empty(result); }
[Fact] internal void TestEmptyString() { string s = ""; string sub = "test"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Empty(result); }
[Fact] internal void TestEmptySubstring() { string s = "hello"; string sub = ""; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(6, result.Length); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(2, result[2]); Assert.Equal(3, result[3]); Assert.Equal(4, result[4]); Assert.Equal(5, result[5]); }
[Fact] internal void TestBothStringsEmpty() { string s = ""; string sub = ""; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] internal void TestOverlappingSubstrings() { string s = "aaaa"; string sub = "aa"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(3, result.Length); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(2, result[2]); }
[Fact] internal void TestSubstringAtStart() { string s = "abcdefg"; string sub = "abc"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] internal void TestSubstringAtEnd() { string s = "abcdefg"; string sub = "efg"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Single(result); Assert.Equal(4, result[0]); }
[Fact] internal void TestSingleCharacterSubstring() { string s = "abcabc"; string sub = "a"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(2, result.Length); Assert.Equal(0, result[0]); Assert.Equal(3, result[1]); }
[Fact] internal void TestSubstringLongerThanString() { string s = "abc"; string sub = "abcdefg"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Empty(result); }
[Fact] internal void TestSubstringEqualToString() { string s = "hello"; string sub = "hello"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Single(result); Assert.Equal(0, result[0]); }

    }
}
