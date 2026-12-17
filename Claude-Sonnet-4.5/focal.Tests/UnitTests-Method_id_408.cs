using Xunit;

namespace focal.Tests
{
    public class Method_id_408Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothStringsEmptyNoIteration() { char[,] matrix = new char[1, 1]; string resA = ""; string resB = ""; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("", resA); Assert.Equal("", resB); }
[Fact] public void TestSingleCharacterDeletion() { char[,] matrix = new char[2, 2]; matrix[1, 1] = 'd'; string resA = "A"; string resB = "B"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("A", resA); Assert.Equal("-", resB); }
[Fact] public void TestSingleCharacterInsertion() { char[,] matrix = new char[2, 2]; matrix[1, 1] = 'i'; string resA = "A"; string resB = "B"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("-", resA); Assert.Equal("B", resB); }
[Fact] public void TestSingleCharacterMatch() { char[,] matrix = new char[2, 2]; matrix[1, 1] = 'm'; string resA = "A"; string resB = "B"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("A", resA); Assert.Equal("B", resB); }
[Fact] public void TestMultipleOperationsDeletionThenMatch() { char[,] matrix = new char[3, 3]; matrix[2, 2] = 'd'; matrix[2, 1] = 'm'; string resA = "AB"; string resB = "CD"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("AB", resA); Assert.Equal("-D", resB); }
[Fact] public void TestMultipleOperationsInsertionThenMatch() { char[,] matrix = new char[3, 3]; matrix[2, 2] = 'i'; matrix[1, 2] = 'm'; string resA = "AB"; string resB = "CD"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("-B", resA); Assert.Equal("CD", resB); }
[Fact] public void TestMultipleOperationsMatchThenDeletion() { char[,] matrix = new char[3, 3]; matrix[2, 2] = 'm'; matrix[1, 1] = 'd'; string resA = "AB"; string resB = "CD"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("AB", resA); Assert.Equal("CD", resB); }
[Fact] public void TestMultipleOperationsMatchThenInsertion() { char[,] matrix = new char[3, 3]; matrix[2, 2] = 'm'; matrix[1, 2] = 'i'; string resA = "AB"; string resB = "CD"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("AB", resA); Assert.Equal("CD", resB); }
[Fact] public void TestComplexSequenceAllOperations() { char[,] matrix = new char[4, 4]; matrix[3, 3] = 'd'; matrix[3, 2] = 'i'; matrix[2, 2] = 'm'; string resA = "ABC"; string resB = "DEF"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("C-B", resA); Assert.Equal("-FE", resB); }
[Fact] public void TestOnlyDeletions() { char[,] matrix = new char[2, 4]; matrix[1, 3] = 'd'; matrix[1, 2] = 'd'; matrix[1, 1] = 'd'; string resA = "ABC"; string resB = "D"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("ABC", resA); Assert.Equal("---", resB); }
[Fact] public void TestOnlyInsertions() { char[,] matrix = new char[4, 2]; matrix[3, 1] = 'i'; matrix[2, 1] = 'i'; matrix[1, 1] = 'i'; string resA = "A"; string resB = "BCD"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("---", resA); Assert.Equal("BCD", resB); }
[Fact] public void TestOnlyMatches() { char[,] matrix = new char[4, 4]; matrix[3, 3] = 'm'; matrix[2, 2] = 'm'; matrix[1, 1] = 'm'; string resA = "ABC"; string resB = "DEF"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("ABC", resA); Assert.Equal("DEF", resB); }
[Fact] public void TestLongerStringA() { char[,] matrix = new char[3, 6]; matrix[2, 5] = 'd'; matrix[2, 4] = 'd'; matrix[2, 3] = 'd'; matrix[2, 2] = 'd'; matrix[2, 1] = 'm'; string resA = "ABCDE"; string resB = "FG"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("ABCDE", resA); Assert.Equal("----G", resB); }
[Fact] public void TestLongerStringB() { char[,] matrix = new char[6, 3]; matrix[5, 2] = 'i'; matrix[4, 2] = 'i'; matrix[3, 2] = 'i'; matrix[2, 2] = 'i'; matrix[1, 1] = 'm'; string resA = "AB"; string resB = "CDEFG"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("----B", resA); Assert.Equal("CDEFG", resB); }

    }
}
