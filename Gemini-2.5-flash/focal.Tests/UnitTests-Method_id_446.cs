using Xunit;

namespace focal.Tests
{
    public class Method_id_446Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void Search2DMatrixTargetFoundInMiddle(){int[,] mat = new int[,] { { 1, 3, 5, 7 }, { 10, 11, 16, 20 }, { 23, 30, 34, 60 } };int target = 11;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.True(result);}
[Fact]public void Search2DMatrixTargetFoundAtBeginning(){int[,] mat = new int[,] { { 1, 3, 5, 7 }, { 10, 11, 16, 20 }, { 23, 30, 34, 60 } };int target = 1;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.True(result);}
[Fact]public void Search2DMatrixTargetFoundAtEnd(){int[,] mat = new int[,] { { 1, 3, 5, 7 }, { 10, 11, 16, 20 }, { 23, 30, 34, 60 } };int target = 60;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.True(result);}
[Fact]public void Search2DMatrixTargetNotFoundSmallerThanAll(){int[,] mat = new int[,] { { 1, 3, 5, 7 }, { 10, 11, 16, 20 }, { 23, 30, 34, 60 } };int target = 0;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.False(result);}
[Fact]public void Search2DMatrixTargetNotFoundLargerThanAll(){int[,] mat = new int[,] { { 1, 3, 5, 7 }, { 10, 11, 16, 20 }, { 23, 30, 34, 60 } };int target = 61;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.False(result);}
[Fact]public void Search2DMatrixTargetNotFoundInBetween(){int[,] mat = new int[,] { { 1, 3, 5, 7 }, { 10, 11, 16, 20 }, { 23, 30, 34, 60 } };int target = 15;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.False(result);}
[Fact]public void Search2DMatrixEmptyMatrixZeroRows(){int[,] mat = new int[0, 5];int target = 10;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.False(result);}
[Fact]public void Search2DMatrixEmptyMatrixZeroColumns(){int[,] mat = new int[5, 0];int target = 10;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.False(result);}
[Fact]public void Search2DMatrixSingleElementMatrixTargetFound(){int[,] mat = new int[,] { { 5 } };int target = 5;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.True(result);}
[Fact]public void Search2DMatrixSingleElementMatrixTargetNotFound(){int[,] mat = new int[,] { { 5 } };int target = 10;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.False(result);}
[Fact]public void Search2DMatrixOneRowTargetFound(){int[,] mat = new int[,] { { 1, 3, 5, 7 } };int target = 5;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.True(result);}
[Fact]public void Search2DMatrixOneRowTargetNotFound(){int[,] mat = new int[,] { { 1, 3, 5, 7 } };int target = 4;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.False(result);}
[Fact]public void Search2DMatrixOneColumnTargetFound(){int[,] mat = new int[,] { { 1 }, { 3 }, { 5 }, { 7 } };int target = 5;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.True(result);}
[Fact]public void Search2DMatrixOneColumnTargetNotFound(){int[,] mat = new int[,] { { 1 }, { 3 }, { 5 }, { 7 } };int target = 4;bool result = Method_id_446.Search2DMatrix(mat, target);Assert.False(result);}

    }
}
