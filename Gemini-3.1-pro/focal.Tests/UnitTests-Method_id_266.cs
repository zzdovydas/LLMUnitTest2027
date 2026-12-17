using Xunit;

namespace focal.Tests
{
    public class Method_id_266Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringsReturnsMatrixOfZeros() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("", "", false); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] public void TestSingleCharacterMatchCaseSensitive() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("A", "A", false); Assert.Equal(0, result[0, 0]); Assert.Equal(0, result[0, 1]); Assert.Equal(0, result[1, 0]); Assert.Equal(1, result[1, 1]); }
[Fact] public void TestSingleCharacterMismatchCaseSensitive() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("A", "a", false); Assert.Equal(0, result[1, 1]); }
[Fact] public void TestSingleCharacterMatchIgnoreCase() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("A", "a", true); Assert.Equal(1, result[1, 1]); }
[Fact] public void TestSubsequenceMatrixCalculationLogic() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("ABC", "AC", false); Assert.Equal(2, result[3, 2]); Assert.Equal(1, result[2, 2]); Assert.Equal(1, result[2, 1]); Assert.Equal(1, result[3, 1]); }
[Fact] public void TestSubsequenceMatrixWithNoMatches() { var result = Method_id_266.CreateLongestCommonSubsequenceMatrix("ABC", "DEF", false); Assert.Equal(0, result[3, 3]); }
[Fact] public void TestNullFirstStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_266.CreateLongestCommonSubsequenceMatrix(null, "A", false)); }
[Fact] public void TestNullSecondStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_266.CreateLongestCommonSubsequenceMatrix("A", null, false)); }

    }
}
