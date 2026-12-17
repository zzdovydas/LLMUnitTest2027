using Xunit;

namespace focal.Tests
{
    public class Method_id_267Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroLengthsReturnsEmptyString() { int[,] lcsMatrix = new int[1, 1]; string result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "a", "b", 0, 0, false); Assert.Equal(string.Empty, result); }
[Fact] public void TestCharacterMatchIgnoreCaseTrue() { int[,] lcsMatrix = new int[2, 2]; string result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "Ax", "aX", 2, 2, true); Assert.Equal("AX", result.ToUpper()); }
[Fact] public void TestCharacterMatchIgnoreCaseFalse() { int[,] lcsMatrix = new int[2, 2]; string result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "ab", "ab", 2, 2, false); Assert.Equal("ab", result); }
[Fact] public void TestCharacterNoMatchColumnGreater() { int[,] lcsMatrix = new int[3, 3]; lcsMatrix[2, 1] = 2; lcsMatrix[1, 2] = 1; string result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "abc", "adc", 2, 2, false); Assert.Equal(Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "abc", "adc", 2, 1, false), result); }
[Fact] public void TestCharacterNoMatchRowGreaterOrEqual() { int[,] lcsMatrix = new int[3, 3]; lcsMatrix[2, 1] = 1; lcsMatrix[1, 2] = 2; string result = Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "abc", "adc", 2, 2, false); Assert.Equal(Method_id_267.GetLongestCommonSubsequenceBackTrack(lcsMatrix, "abc", "adc", 1, 2, false), result); }

    }
}
