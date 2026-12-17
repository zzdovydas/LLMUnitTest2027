using Xunit;

namespace focal.Tests
{
    public class Method_id_478Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void EndpointIsNegativeReturnsFalse() { var target = new Method_id_478(); var matrix = new string[,] { { "G" } }; var result = target.CheckingBlocksPlusSizeNorth(matrix, 1, 0, -1, 1, 0, 0); Assert.False(result); }
[Fact] public void RowIsZeroReturnsFalse() { var target = new Method_id_478(); var matrix = new string[,] { { "G" } }; var result = target.CheckingBlocksPlusSizeNorth(matrix, 0, 0, 0, 1, 0, 0); Assert.False(result); }
[Fact] public void MatrixNotGReturnsFalse() { var target = new Method_id_478(); var matrix = new string[,] { { "R" } }; var result = target.CheckingBlocksPlusSizeNorth(matrix, 1, 0, 0, 1, 0, 0); Assert.False(result); }
[Fact] public void MatrixNotGSizeZeroReturnsTrue() { var target = new Method_id_478(); var matrix = new string[,] { { "R" } }; var result = target.CheckingBlocksPlusSizeNorth(matrix, 1, 0, 0, 0, 0, 0); Assert.True(result); }
[Fact] public void MatrixAllGCountEqualsSizeReturnsTrue() { var target = new Method_id_478(); var matrix = new string[,] { { "G" }, { "G" }, { "G" } }; var result = target.CheckingBlocksPlusSizeNorth(matrix, 3, 0, 0, 3, 0, 0); Assert.True(result); }
[Fact] public void MatrixAllGCountNotEqualsSizeReturnsFalse() { var target = new Method_id_478(); var matrix = new string[,] { { "G" }, { "G" }, { "G" } }; var result = target.CheckingBlocksPlusSizeNorth(matrix, 3, 0, 0, 2, 0, 0); Assert.False(result); }
[Fact] public void LoopConditionFalseCountEqualsSizeReturnsTrue() { var target = new Method_id_478(); var matrix = new string[,] { { "G" }, { "G" } }; var result = target.CheckingBlocksPlusSizeNorth(matrix, 2, 0, 2, 0, 0, 0); Assert.True(result); }

    }
}
