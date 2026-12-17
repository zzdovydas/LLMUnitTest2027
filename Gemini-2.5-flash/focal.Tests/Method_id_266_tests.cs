using Xunit;

namespace focal.Tests
{
    public class Method_id_266Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringsReturnCorrectMatrix() { int[,] actualMatrix = Method_id_266.CreateLongestCommonSubsequenceMatrix("", "", false); Assert.Equal(0, actualMatrix.GetLength(0)); Assert.Equal(0, actualMatrix.GetLength(1)); }
[Fact] public void TestOneEmptyStringReturnCorrectMatrix() { int[,] actualMatrix1 = Method_id_266.CreateLongestCommonSubsequenceMatrix("A", "", false); Assert.Equal(2, actualMatrix1.GetLength(0)); Assert.Equal(1, actualMatrix1.GetLength(1)); Assert.Equal(0, actualMatrix1[1,0]); int[,] actualMatrix2 = Method_id_266.CreateLongestCommonSubsequenceMatrix("", "B", false); Assert.Equal(1, actualMatrix2.GetLength(0)); Assert.Equal(2, actualMatrix2.GetLength(1)); Assert.Equal(0, actualMatrix2[0,1]); }
[Fact] public void TestLcsMatrixPopulatedCorrectlyForSimpleCase() { string one = "ABC"; string two = "AXBC"; bool ignoreCase = false; int[,] actualMatrix = Method_id_266.CreateLongestCommonSubsequenceMatrix(one, two, ignoreCase); Assert.Equal(3, actualMatrix[one.Length, two.Length]); Assert.Equal(1, actualMatrix[1,1]); Assert.Equal(1, actualMatrix[1,2]); Assert.Equal(2, actualMatrix[2,3]); Assert.Equal(3, actualMatrix[3,4]); }
[Theory] [InlineData("", "", false, 0)] [InlineData("A", "", false, 0)] [InlineData("", "B", false, 0)] [InlineData("ABC", "DEF", false, 0)] [InlineData("ABC", "DEF", true, 0)] [InlineData("ABC", "ABC", false, 3)] [InlineData("abc", "ABC", true, 3)] [InlineData("AbC", "aBc", true, 3)] [InlineData("AbC", "aBc", false, 0)] [InlineData("AGGTAB", "GXTXAYB", false, 4)] [InlineData("AGGTAB", "gxtxayb", true, 4)] [InlineData("A", "A", false, 1)] [InlineData("A", "B", false, 0)] [InlineData("test", "best", false, 3)] [InlineData("test", "BEST", true, 4)] public void TestVariousScenariosUsingTheory(string one, string two, bool ignoreCase, int expectedLcsLength) { int[,] actualMatrix = Method_id_266.CreateLongestCommonSubsequenceMatrix(one, two, ignoreCase); Assert.Equal(expectedLcsLength, actualMatrix[one.Length, two.Length]); }

    }
}
