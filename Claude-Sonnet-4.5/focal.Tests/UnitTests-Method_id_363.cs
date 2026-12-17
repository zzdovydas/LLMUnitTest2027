using Xunit;

namespace focal.Tests
{
    public class Method_id_363Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestRightEqualsNReturnsRight() { string concatStr = "abc"; int n = 3; int left = 0; int right = 3; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(3, result); }
[Fact] internal void TestMatchingCharactersIncrementsRight() { string concatStr = "aaaa"; int n = 4; int left = 0; int right = 1; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(4, result); }
[Fact] internal void TestNoMatchingCharactersReturnsRight() { string concatStr = "abcd"; int n = 4; int left = 0; int right = 1; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(1, result); }
[Fact] internal void TestPartialMatchingCharacters() { string concatStr = "aabcd"; int n = 5; int left = 0; int right = 1; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(2, result); }
[Fact] internal void TestRightAtBoundary() { string concatStr = "aaa"; int n = 3; int left = 0; int right = 2; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(3, result); }
[Fact] internal void TestSingleCharacterString() { string concatStr = "a"; int n = 1; int left = 0; int right = 0; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(0, result); }
[Fact] internal void TestDifferentLeftOffset() { string concatStr = "abcabc"; int n = 6; int left = 3; int right = 4; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(6, result); }
[Fact] internal void TestMatchStopsAtDifferentCharacter() { string concatStr = "aaaab"; int n = 5; int left = 0; int right = 1; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(4, result); }
[Fact] internal void TestRightEqualsLeft() { string concatStr = "abc"; int n = 3; int left = 1; int right = 1; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(1, result); }
[Fact] internal void TestLongerStringWithMatches() { string concatStr = "abcdefgabcdefg"; int n = 14; int left = 7; int right = 8; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(14, result); }

    }
}
