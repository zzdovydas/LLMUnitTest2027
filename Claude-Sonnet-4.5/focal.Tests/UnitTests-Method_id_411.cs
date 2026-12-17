using Xunit;

namespace focal.Tests
{
    public class Method_id_411Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBothStringsEmptyReturnsEmptyArray() { int[] result = Method_id_411.GetSubstringIndices("", ""); Assert.Empty(result); }
[Fact] internal void TestSubstringEmptyReturnsEmptyArray() { int[] result = Method_id_411.GetSubstringIndices("hello", ""); Assert.Empty(result); }
[Fact] internal void TestMainStringEmptyReturnsArrayWithSubstringLength() { int[] result = Method_id_411.GetSubstringIndices("", "abc"); Assert.Equal(3, result.Length); Assert.All(result, x => Assert.Equal(0, x)); }
[Fact] internal void TestAllCharactersFoundInOrder() { int[] result = Method_id_411.GetSubstringIndices("hello", "elo"); Assert.Equal(new int[] { 1, 2, 4 }, result); }
[Fact] internal void TestCharactersFoundNonConsecutive() { int[] result = Method_id_411.GetSubstringIndices("abcdef", "ace"); Assert.Equal(new int[] { 0, 2, 4 }, result); }
[Fact] internal void TestNotAllCharactersFound() { int[] result = Method_id_411.GetSubstringIndices("abc", "xyz"); Assert.Equal(new int[] { 0, 0, 0 }, result); }
[Fact] internal void TestPartialMatchOnly() { int[] result = Method_id_411.GetSubstringIndices("abcde", "axy"); Assert.Equal(3, result.Length); Assert.Equal(0, result[0]); Assert.Equal(0, result[1]); Assert.Equal(0, result[2]); }
[Fact] internal void TestSingleCharacterMatch() { int[] result = Method_id_411.GetSubstringIndices("a", "a"); Assert.Equal(new int[] { 0 }, result); }
[Fact] internal void TestSingleCharacterNoMatch() { int[] result = Method_id_411.GetSubstringIndices("a", "b"); Assert.Equal(new int[] { 0 }, result); }
[Fact] internal void TestRepeatedCharactersInMainString() { int[] result = Method_id_411.GetSubstringIndices("aaabbbccc", "abc"); Assert.Equal(new int[] { 0, 3, 6 }, result); }
[Fact] internal void TestSubstringLongerThanMainString() { int[] result = Method_id_411.GetSubstringIndices("ab", "abcdef"); Assert.Equal(6, result.Length); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); }
[Fact] internal void TestMatchAtEndOfMainString() { int[] result = Method_id_411.GetSubstringIndices("abcxyz", "xyz"); Assert.Equal(new int[] { 3, 4, 5 }, result); }
[Fact] internal void TestDuplicateCharactersInSubstring() { int[] result = Method_id_411.GetSubstringIndices("abcabc", "aaa"); Assert.Equal(new int[] { 0, 3, 0 }, result); }
[Fact] internal void TestLoopTerminatesWhenPosReachesSubstringLength() { int[] result = Method_id_411.GetSubstringIndices("abcdefghij", "abc"); Assert.Equal(new int[] { 0, 1, 2 }, result); }
[Fact] internal void TestLoopTerminatesWhenIReachesMainStringLength() { int[] result = Method_id_411.GetSubstringIndices("ab", "abcd"); Assert.Equal(4, result.Length); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(0, result[2]); Assert.Equal(0, result[3]); }

    }
}
