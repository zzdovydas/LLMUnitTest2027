using Xunit;

namespace focal.Tests
{
    public class Method_id_408Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestBothInputsEmptyProduceEmptyResults()
{
    char[,] matrix = new char[1, 1];
    string first = "";
    string second = "";

    Method_id_408.WalkBackwards(matrix, ref first, ref second);

    Assert.Equal("", first);
    Assert.Equal("", second);
}
[Fact]
void TestEmptyFirstInputProducesEmptyResults()
{
    char[,] matrix = new char[3, 1];
    string first = "";
    string second = "XY";

    Method_id_408.WalkBackwards(matrix, ref first, ref second);

    Assert.Equal("", first);
    Assert.Equal("", second);
}
[Fact]
void TestEmptySecondInputProducesEmptyResults()
{
    char[,] matrix = new char[1, 3];
    string first = "XY";
    string second = "";

    Method_id_408.WalkBackwards(matrix, ref first, ref second);

    Assert.Equal("", first);
    Assert.Equal("", second);
}
[Fact]
void TestDeletionBranchProducesCharacterAndGap()
{
    char[,] matrix = new char[2, 2];
    matrix[1, 1] = 'd';
    string first = "A";
    string second = "B";

    Method_id_408.WalkBackwards(matrix, ref first, ref second);

    Assert.Equal("A", first);
    Assert.Equal("-", second);
}
[Fact]
void TestInsertionBranchProducesGapAndCharacter()
{
    char[,] matrix = new char[2, 2];
    matrix[1, 1] = 'i';
    string first = "A";
    string second = "B";

    Method_id_408.WalkBackwards(matrix, ref first, ref second);

    Assert.Equal("-", first);
    Assert.Equal("B", second);
}
[Fact]
void TestDefaultBranchProducesBothCharacters()
{
    char[,] matrix = new char[2, 2];
    matrix[1, 1] = 'x';
    string first = "A";
    string second = "B";

    Method_id_408.WalkBackwards(matrix, ref first, ref second);

    Assert.Equal("A", first);
    Assert.Equal("B", second);
}
[Fact]
void TestMixedBranchesBuildAlignedResults()
{
    char[,] matrix = new char[4, 4];
    matrix[3, 3] = 'd';
    matrix[3, 2] = 'i';
    matrix[2, 2] = 'x';
    matrix[1, 1] = 'x';
    string first = "ABC";
    string second = "XYZ";

    Method_id_408.WalkBackwards(matrix, ref first, ref second);

    Assert.Equal("AB-C", first);
    Assert.Equal("XYZ", second);
}

    }
}
