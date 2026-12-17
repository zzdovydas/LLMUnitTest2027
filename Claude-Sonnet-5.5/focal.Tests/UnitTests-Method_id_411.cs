using Xunit;

namespace focal.Tests
{
    public class Method_id_411Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFullMatchReturnsAllIndices() { var expected = new int[] { 0, 1, 2 }; var actual = Method_id_411.GetSubstringIndices("abc", "abc"); Assert.Equal(expected, actual); }
[Fact] public void TestSubsequenceWithGapsReturnsCorrectIndices() { var expected = new int[] { 0, 2, 4 }; var actual = Method_id_411.GetSubstringIndices("axbxc", "abc"); Assert.Equal(expected, actual); }
[Fact] public void TestPartialMatchLeavesRemainingZeros() { var expected = new int[] { 0, 1, 0 }; var actual = Method_id_411.GetSubstringIndices("abx", "abc"); Assert.Equal(expected, actual); }
[Fact] public void TestNoMatchReturnsZeros() { var expected = new int[] { 0, 0 }; var actual = Method_id_411.GetSubstringIndices("xyz", "ab"); Assert.Equal(expected, actual); }
[Fact] public void TestEmptySubReturnsEmptyArray() { var actual = Method_id_411.GetSubstringIndices("abc", ""); Assert.Empty(actual); }
[Fact] public void TestEmptySourceReturnsZeros() { var expected = new int[] { 0, 0 }; var actual = Method_id_411.GetSubstringIndices("", "ab"); Assert.Equal(expected, actual); }
[Fact] public void TestRepeatedCharactersUsesEarliestMatches() { var expected = new int[] { 0, 1 }; var actual = Method_id_411.GetSubstringIndices("aab", "aa"); Assert.Equal(expected, actual); }
[Fact] public void TestLoopStopsAfterSubFullyMatched() { var expected = new int[] { 1, 3 }; var actual = Method_id_411.GetSubstringIndices("xaxbab", "ab"); Assert.Equal(expected, actual); }
[Fact] public void TestNullSourceThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_411.GetSubstringIndices(null, "a")); }
[Fact] public void TestNullSubThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_411.GetSubstringIndices("abc", null)); }

    }
}
