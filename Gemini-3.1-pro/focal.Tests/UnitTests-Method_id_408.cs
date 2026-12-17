using Xunit;

namespace focal.Tests
{
    public class Method_id_408Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringsWalkBackwards() { char[,] matrix = new char[1, 1]; string resA = ""; string resB = ""; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("", resA); Assert.Equal("", resB); }
[Fact] public void TestMatchCaseWalkBackwards() { char[,] matrix = new char[2, 2]; matrix[1, 1] = 'm'; string resA = "A"; string resB = "B"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("A", resA); Assert.Equal("B", resB); }
[Fact] public void TestDeleteCaseWalkBackwards() { char[,] matrix = new char[2, 2]; matrix[1, 1] = 'd'; string resA = "A"; string resB = "B"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("A", resA); Assert.Equal("-", resB); }
[Fact] public void TestInsertCaseWalkBackwards() { char[,] matrix = new char[2, 2]; matrix[1, 1] = 'i'; string resA = "A"; string resB = "B"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("-", resA); Assert.Equal("B", resB); }
[Fact] public void TestComplexCaseWalkBackwards() { char[,] matrix = new char[3, 3]; matrix[2, 2] = 'd'; matrix[2, 1] = 'i'; matrix[1, 1] = 'm'; string resA = "AB"; string resB = "CD"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("A-B", resA); Assert.Equal("CD-", resB); }

    }
}
