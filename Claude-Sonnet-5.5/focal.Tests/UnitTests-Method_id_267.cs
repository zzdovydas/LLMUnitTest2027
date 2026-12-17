using Xunit;

namespace focal.Tests
{
    public class Method_id_267Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOneLengthZeroReturnsEmpty() { var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var matrix = new int[1, 2]; var result = (string)method.Invoke(null, new object[] { matrix, "", "a", 0, 1, false }); Assert.Equal(string.Empty, result); }
[Fact] public void TestTwoLengthZeroReturnsEmpty() { var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var matrix = new int[2, 1]; var result = (string)method.Invoke(null, new object[] { matrix, "a", "", 1, 0, false }); Assert.Equal(string.Empty, result); }
[Fact] public void TestEqualCharactersReturnsCharacter() { var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var matrix = new int[,] { { 0, 0 }, { 0, 1 } }; var result = (string)method.Invoke(null, new object[] { matrix, "a", "a", 1, 1, false }); Assert.Equal("a", result); }
[Fact] public void TestIgnoreCaseTrueMatchesDifferentCase() { var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var matrix = new int[,] { { 0, 0 }, { 0, 1 } }; var result = (string)method.Invoke(null, new object[] { matrix, "A", "a", 1, 1, true }); Assert.Equal("A", result); }
[Fact] public void TestIgnoreCaseFalseDoesNotMatchDifferentCase() { var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var matrix = new int[2, 2]; var result = (string)method.Invoke(null, new object[] { matrix, "A", "a", 1, 1, false }); Assert.Equal(string.Empty, result); }
[Fact] public void TestLeftCellGreaterMovesTwoIndexBack() { var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var matrix = new int[,] { { 0, 0, 0 }, { 0, 1, 1 } }; var result = (string)method.Invoke(null, new object[] { matrix, "a", "ab", 1, 2, false }); Assert.Equal("a", result); }
[Fact] public void TestUpCellNotSmallerMovesOneIndexBack() { var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var matrix = new int[,] { { 0, 0 }, { 0, 1 }, { 0, 1 } }; var result = (string)method.Invoke(null, new object[] { matrix, "ab", "a", 2, 1, false }); Assert.Equal("a", result); }
[Fact] public void TestMultipleCharactersReturnsLongestCommonSubsequence() { var method = typeof(Method_id_267).GetMethod("GetLongestCommonSubsequenceBackTrack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var matrix = new int[,] { { 0, 0, 0 }, { 0, 1, 1 }, { 0, 1, 1 }, { 0, 1, 2 } }; var result = (string)method.Invoke(null, new object[] { matrix, "abc", "ac", 3, 2, false }); Assert.Equal("ac", result); }

    }
}
