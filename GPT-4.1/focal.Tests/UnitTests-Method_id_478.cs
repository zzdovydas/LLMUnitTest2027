using Xunit;

namespace focal.Tests
{
    public class Method_id_478Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CheckingBlocksPlusSizeNorth_EndpointLessThanZero_ReturnsFalse() { var instance = new Method_id_478(); string[,] matrix = new string[3,3]; int row = 1, column = 1, endpoint = -1, size = 2, count = 0, starpoint = 0; bool result = instance.CheckingBlocksPlusSizeNorth(matrix, row, column, endpoint, size, count, starpoint); Assert.False(result); }
[Fact] public void CheckingBlocksPlusSizeNorth_StarpointLessThanZero_ReturnsFalse() { var instance = new Method_id_478(); string[,] matrix = new string[3,3]; int row = 0, column = 1, endpoint = 0, size = 2, count = 0, starpoint = 0; bool result = instance.CheckingBlocksPlusSizeNorth(matrix, row, column, endpoint, size, count, starpoint); Assert.False(result); }
[Fact] public void CheckingBlocksPlusSizeNorth_NotAllGCellsInColumn_ReturnsFalse() { var instance = new Method_id_478(); string[,] matrix = new string[,] { {"X", "X"}, {"G", "G"}, {"X", "X"}}; int row = 2, column = 1, endpoint = 0, size = 2, count = 0, starpoint = 0; bool result = instance.CheckingBlocksPlusSizeNorth(matrix, row, column, endpoint, size, count, starpoint); Assert.False(result); }
[Fact] public void CheckingBlocksPlusSizeNorth_ExactlySizeGCells_ReturnsTrue() { var instance = new Method_id_478(); string[,] matrix = new string[,] { {"X", "G"}, {"G", "G"}, {"X", "G"}}; int row = 2, column = 1, endpoint = 0, size = 2, count = 0, starpoint = 0; bool result = instance.CheckingBlocksPlusSizeNorth(matrix, row, column, endpoint, size, count, starpoint); Assert.True(result); }
[Fact] public void CheckingBlocksPlusSizeNorth_LessThanSizeGCells_ReturnsFalse() { var instance = new Method_id_478(); string[,] matrix = new string[,] { {"G", "G"}, {"X", "G"}, {"X", "G"}}; int row = 2, column = 1, endpoint = 0, size = 3, count = 0, starpoint = 0; bool result = instance.CheckingBlocksPlusSizeNorth(matrix, row, column, endpoint, size, count, starpoint); Assert.False(result); }

    }
}
