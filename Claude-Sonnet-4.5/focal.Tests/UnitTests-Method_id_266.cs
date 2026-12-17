using Xunit;

namespace focal.Tests
{
    public class Method_id_266Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringsReturnsMatrixOfZeros() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("", "", false); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] internal void TestIdenticalStringsCaseSensitiveReturnsCorrectMatrix() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("ABC", "ABC", false); Assert.Equal(4, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(3, result[3, 3]); }
[Fact] internal void TestDifferentStringsCaseSensitiveReturnsCorrectMatrix() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("abc", "def", false); Assert.Equal(4, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(0, result[3, 3]); }
[Fact] internal void TestPartialMatchCaseSensitiveReturnsCorrectMatrix() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("ABCD", "ACBD", false); Assert.Equal(5, result.GetLength(0)); Assert.Equal(5, result.GetLength(1)); Assert.Equal(3, result[4, 4]); }
[Fact] internal void TestIgnoreCaseTrueWithDifferentCasesReturnsCorrectMatrix() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("abc", "ABC", true); Assert.Equal(4, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(3, result[3, 3]); }
[Fact] internal void TestIgnoreCaseFalseWithDifferentCasesReturnsZero() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("abc", "ABC", false); Assert.Equal(4, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(0, result[3, 3]); }
[Fact] internal void TestSingleCharacterMatchCaseSensitive() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("A", "A", false); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(1, result[1, 1]); }
[Fact] internal void TestSingleCharacterNoMatchCaseSensitive() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("A", "B", false); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(0, result[1, 1]); }
[Fact] internal void TestFirstStringEmptySecondStringNotEmpty() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("", "ABC", false); Assert.Equal(1, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(0, result[0, 3]); }
[Fact] internal void TestFirstStringNotEmptySecondStringEmpty() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("ABC", "", false); Assert.Equal(4, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[3, 0]); }
[Fact] internal void TestComplexLCSCaseSensitive() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("AGGTAB", "GXTXAYB", false); Assert.Equal(7, result.GetLength(0)); Assert.Equal(8, result.GetLength(1)); Assert.Equal(4, result[6, 7]); }
[Fact] internal void TestIgnoreCaseMixedCaseStrings() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("AbC", "aBc", true); Assert.Equal(4, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(3, result[3, 3]); }
[Fact] internal void TestNoCommonSubsequenceCaseSensitive() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("XYZ", "ABC", false); Assert.Equal(4, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(0, result[3, 3]); }
[Fact] internal void TestMatrixValuesIncrementCorrectly() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("AB", "AB", false); Assert.Equal(0, result[0, 0]); Assert.Equal(0, result[0, 1]); Assert.Equal(0, result[1, 0]); Assert.Equal(1, result[1, 1]); Assert.Equal(1, result[1, 2]); Assert.Equal(1, result[2, 1]); Assert.Equal(2, result[2, 2]); }
[Fact] internal void TestMaxFunctionInElseBranch() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("AC", "BC", false); Assert.Equal(3, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.Equal(0, result[1, 1]); Assert.Equal(1, result[2, 2]); }

    }
}
