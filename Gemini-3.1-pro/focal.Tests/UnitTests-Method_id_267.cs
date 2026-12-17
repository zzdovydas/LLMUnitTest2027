using Xunit;

namespace focal.Tests
{
    public class Method_id_267Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOneLengthZeroReturnsEmpty() { var lcsMatrix = new int[1, 1]; var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (string)method.Invoke(null, new object[] { lcsMatrix, "a", "b", 0, 1, false }); Assert.Equal(string.Empty, result); }
[Fact] public void TestTwoLengthZeroReturnsEmpty() { var lcsMatrix = new int[1, 1]; var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (string)method.Invoke(null, new object[] { lcsMatrix, "a", "b", 1, 0, false }); Assert.Equal(string.Empty, result); }
[Fact] public void TestCharactersEqualExactCaseReturnsMatchedChar() { var lcsMatrix = new int[2, 2]; var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (string)method.Invoke(null, new object[] { lcsMatrix, "a", "a", 1, 1, false }); Assert.Equal("a", result); }
[Fact] public void TestCharactersEqualIgnoreCaseReturnsMatchedChar() { var lcsMatrix = new int[2, 2]; var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (string)method.Invoke(null, new object[] { lcsMatrix, "a", "A", 1, 1, true }); Assert.Equal("a", result); }
[Fact] public void TestCharactersNotEqualLeftGreaterThanUpReturnsRecursiveTwoLengthMinusOne() { var lcsMatrix = new int[2, 2]; lcsMatrix[1, 0] = 1; lcsMatrix[0, 1] = 0; var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (string)method.Invoke(null, new object[] { lcsMatrix, "a", "b", 1, 1, false }); Assert.Equal(string.Empty, result); }
[Fact] public void TestCharactersNotEqualLeftLessThanOrEqualUpReturnsRecursiveOneLengthMinusOne() { var lcsMatrix = new int[2, 2]; lcsMatrix[1, 0] = 0; lcsMatrix[0, 1] = 1; var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (string)method.Invoke(null, new object[] { lcsMatrix, "a", "b", 1, 1, false }); Assert.Equal(string.Empty, result); }
[Fact] public void TestMultiStepBackTrack() { var lcsMatrix = new int[3, 3]; lcsMatrix[2, 1] = 1; lcsMatrix[1, 2] = 2; lcsMatrix[1, 1] = 1; lcsMatrix[0, 2] = 0; var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (string)method.Invoke(null, new object[] { lcsMatrix, "ab", "ac", 2, 2, false }); Assert.Equal("a", result); }

    }
}
