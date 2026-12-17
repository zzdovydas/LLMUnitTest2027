using Xunit;

namespace focal.Tests
{
    public class Method_id_267Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothStringsEmptyReturnsEmptyString() { var lcsMatrix = new int[1, 1]; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "", "", 0, 0, false); Assert.Equal(string.Empty, result); }
[Fact] public void TestOneLengthZeroReturnsEmptyString() { var lcsMatrix = new int[1, 2]; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "", "ab", 0, 2, false); Assert.Equal(string.Empty, result); }
[Fact] public void TestTwoLengthZeroReturnsEmptyString() { var lcsMatrix = new int[2, 1]; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "ab", "", 2, 0, false); Assert.Equal(string.Empty, result); }
[Fact] public void TestMatchingCharactersIgnoreCaseFalse() { var lcsMatrix = new int[2, 2]; lcsMatrix[0, 0] = 0; lcsMatrix[0, 1] = 0; lcsMatrix[1, 0] = 0; lcsMatrix[1, 1] = 1; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "a", "a", 1, 1, false); Assert.Equal("a", result); }
[Fact] public void TestMatchingCharactersIgnoreCaseTrue() { var lcsMatrix = new int[2, 2]; lcsMatrix[0, 0] = 0; lcsMatrix[0, 1] = 0; lcsMatrix[1, 0] = 0; lcsMatrix[1, 1] = 1; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "a", "A", 1, 1, true); Assert.Equal("a", result); }
[Fact] public void TestNonMatchingCharactersIgnoreCaseTrue() { var lcsMatrix = new int[2, 2]; lcsMatrix[0, 0] = 0; lcsMatrix[0, 1] = 0; lcsMatrix[1, 0] = 0; lcsMatrix[1, 1] = 0; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "a", "b", 1, 1, true); Assert.Equal(string.Empty, result); }
[Fact] public void TestLeftPathGreaterThanTopPath() { var lcsMatrix = new int[3, 3]; lcsMatrix[0, 0] = 0; lcsMatrix[0, 1] = 0; lcsMatrix[0, 2] = 0; lcsMatrix[1, 0] = 0; lcsMatrix[1, 1] = 0; lcsMatrix[1, 2] = 1; lcsMatrix[2, 0] = 0; lcsMatrix[2, 1] = 0; lcsMatrix[2, 2] = 1; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "ab", "cb", 2, 2, false); Assert.Equal("b", result); }
[Fact] public void TestTopPathGreaterThanOrEqualLeftPath() { var lcsMatrix = new int[3, 3]; lcsMatrix[0, 0] = 0; lcsMatrix[0, 1] = 0; lcsMatrix[0, 2] = 0; lcsMatrix[1, 0] = 0; lcsMatrix[1, 1] = 0; lcsMatrix[1, 2] = 0; lcsMatrix[2, 0] = 0; lcsMatrix[2, 1] = 1; lcsMatrix[2, 2] = 1; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "ba", "bc", 2, 2, false); Assert.Equal("b", result); }
[Fact] public void TestComplexLCSWithMatchingCharacters() { var lcsMatrix = new int[4, 4]; lcsMatrix[0, 0] = 0; lcsMatrix[0, 1] = 0; lcsMatrix[0, 2] = 0; lcsMatrix[0, 3] = 0; lcsMatrix[1, 0] = 0; lcsMatrix[1, 1] = 1; lcsMatrix[1, 2] = 1; lcsMatrix[1, 3] = 1; lcsMatrix[2, 0] = 0; lcsMatrix[2, 1] = 1; lcsMatrix[2, 2] = 1; lcsMatrix[2, 3] = 2; lcsMatrix[3, 0] = 0; lcsMatrix[3, 1] = 1; lcsMatrix[3, 2] = 2; lcsMatrix[3, 3] = 2; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "abc", "adc", 3, 3, false); Assert.Equal("ac", result); }
[Fact] public void TestCaseInsensitiveMatching() { var lcsMatrix = new int[4, 4]; lcsMatrix[0, 0] = 0; lcsMatrix[0, 1] = 0; lcsMatrix[0, 2] = 0; lcsMatrix[0, 3] = 0; lcsMatrix[1, 0] = 0; lcsMatrix[1, 1] = 1; lcsMatrix[1, 2] = 1; lcsMatrix[1, 3] = 1; lcsMatrix[2, 0] = 0; lcsMatrix[2, 1] = 1; lcsMatrix[2, 2] = 2; lcsMatrix[2, 3] = 2; lcsMatrix[3, 0] = 0; lcsMatrix[3, 1] = 1; lcsMatrix[3, 2] = 2; lcsMatrix[3, 3] = 3; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "AbC", "aBc", 3, 3, true); Assert.Equal("AbC", result); }
[Fact] public void TestCaseSensitiveNonMatching() { var lcsMatrix = new int[2, 2]; lcsMatrix[0, 0] = 0; lcsMatrix[0, 1] = 0; lcsMatrix[1, 0] = 0; lcsMatrix[1, 1] = 0; var result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "a", "A", 1, 1, false); Assert.Equal(string.Empty, result); }

    }
}
