using Xunit;

namespace focal.Tests
{
    public class Method_id_266Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothStringsEmptyReturnsZeroMatrix() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix(string.Empty, string.Empty, false); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0,0]); }
[Fact] public void TestFirstStringEmptyReturnsZeroMatrix() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix(string.Empty, "abc", false); Assert.Equal(1, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); for (int j = 0; j < 4; j++) Assert.Equal(0, result[0,j]); }
[Fact] public void TestSecondStringEmptyReturnsZeroMatrix() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("abc", string.Empty, false); Assert.Equal(4, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); for (int i = 0; i < 4; i++) Assert.Equal(0, result[i, 0]); }
[Fact] public void TestIdenticalStringsNoIgnoreCase() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("abc", "abc", false); Assert.Equal(4, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(3, result[3,3]); }
[Fact] public void TestIdenticalStringsWithIgnoreCase() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("aBc", "AbC", true); Assert.Equal(4, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(3, result[3,3]); }
[Fact] public void TestNoCommonSubsequence() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("abc", "def", false); Assert.Equal(0, result[3,3]); }
[Fact] public void TestPartialMatchNoIgnoreCase() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("abcde", "ace", false); Assert.Equal(5, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(3, result[5,3]); }
[Fact] public void TestPartialMatchWithIgnoreCase() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("aBcDe", "AcE", true); Assert.Equal(5, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(3, result[5,3]); }
[Fact] public void TestCaseSensitivity() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("abc", "ABC", false); Assert.Equal(0, result[3,3]); }

    }
}
