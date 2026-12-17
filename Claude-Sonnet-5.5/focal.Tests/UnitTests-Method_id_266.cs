using Xunit;

namespace focal.Tests
{
    public class Method_id_266Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringsReturnsSingleZeroMatrix() { var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[,])method.Invoke(null, new object[] { "", "", false }); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] public void TestFirstEmptyStringReturnsZeroMatrixWithCorrectDimensions() { var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[,])method.Invoke(null, new object[] { "", "abc", false }); Assert.Equal(1, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(0, result[0, 3]); }
[Fact] public void TestSecondEmptyStringReturnsZeroMatrixWithCorrectDimensions() { var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[,])method.Invoke(null, new object[] { "abc", "", true }); Assert.Equal(4, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[3, 0]); }
[Fact] public void TestIdenticalStringsCaseSensitiveReturnsFullLength() { var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[,])method.Invoke(null, new object[] { "abc", "abc", false }); Assert.Equal(3, result[3, 3]); Assert.Equal(1, result[1, 1]); Assert.Equal(2, result[2, 2]); }
[Fact] public void TestDifferentCaseCaseSensitiveReturnsZero() { var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[,])method.Invoke(null, new object[] { "ABC", "abc", false }); Assert.Equal(0, result[3, 3]); }
[Fact] public void TestDifferentCaseIgnoreCaseReturnsFullLength() { var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[,])method.Invoke(null, new object[] { "ABC", "abc", true }); Assert.Equal(3, result[3, 3]); }
[Fact] public void TestPartialMatchUsesMaxOfNeighbors() { var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[,])method.Invoke(null, new object[] { "abcde", "ace", false }); Assert.Equal(6, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(3, result[5, 3]); Assert.Equal(1, result[2, 1]); Assert.Equal(2, result[3, 2]); }
[Fact] public void TestNoCommonCharactersReturnsZero() { var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[,])method.Invoke(null, new object[] { "abc", "xyz", true }); Assert.Equal(0, result[3, 3]); }
[Fact] public void TestIgnoreCasePartialMatchReturnsExpectedLength() { var method = typeof(Method_id_266).GetMethod("CreateLongestCommonSubsequenceMatrix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[,])method.Invoke(null, new object[] { "AXB", "abc", true }); Assert.Equal(2, result[3, 3]); }

    }
}
