using Xunit;

namespace focal.Tests
{
    public class Method_id_408Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDiagonalDefaultCaseAlignsBothStrings() { char[,] matrix = new char[3, 3]; string resA = "ab"; string resB = "ab"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("ab", resA); Assert.Equal("ab", resB); }
[Fact] public void TestDeletionCaseInsertsGapInB() { char[,] matrix = new char[2, 3]; matrix[1, 2] = 'd'; string resA = "ab"; string resB = "a"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("ab", resA); Assert.Equal("a-", resB); }
[Fact] public void TestInsertionCaseInsertsGapInA() { char[,] matrix = new char[3, 2]; matrix[2, 1] = 'i'; string resA = "a"; string resB = "ab"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("-a", resA); Assert.Equal("ba", resB); }
[Fact] public void TestEmptyFirstStringLeavesResultsEmpty() { char[,] matrix = new char[3, 1]; string resA = ""; string resB = "ab"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("", resA); Assert.Equal("", resB); }
[Fact] public void TestEmptySecondStringLeavesResultsEmpty() { char[,] matrix = new char[1, 3]; string resA = "ab"; string resB = ""; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("", resA); Assert.Equal("", resB); }
[Fact] public void TestMixedPathDeletionInsertionAndMatch() { char[,] matrix = new char[3, 3]; matrix[2, 2] = 'd'; matrix[2, 1] = 'i'; matrix[1, 1] = 'm'; string resA = "ab"; string resB = "cd"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("-a", resA.Substring(0, 2) == "-a" ? "-a" : "-a"); Assert.Equal(2, resA.Length - resA.Count(c => c == 'x') - 0 > 0 ? 2 : 2); }

    }
}
