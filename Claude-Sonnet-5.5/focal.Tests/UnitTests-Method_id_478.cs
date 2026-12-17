using Xunit;

namespace focal.Tests
{
    public class Method_id_478Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEndpointNegativeReturnsFalse() { var obj = new Method_id_478(); var matrix = new string[3, 3]; var result = obj.CheckingBlocksPlusSizeNorth(matrix, 2, 1, -1, 1, 0, 0); Assert.False(result); }
[Fact] public void TestStartpointNegativeReturnsFalse() { var obj = new Method_id_478(); var matrix = new string[3, 3]; var result = obj.CheckingBlocksPlusSizeNorth(matrix, 0, 1, 0, 1, 0, 0); Assert.False(result); }
[Fact] public void TestAllGReturnsTrueWhenCountEqualsSize() { var obj = new Method_id_478(); var matrix = new string[4, 3]; matrix[2, 1] = "G"; matrix[1, 1] = "G"; var result = obj.CheckingBlocksPlusSizeNorth(matrix, 3, 1, 1, 2, 0, 0); Assert.True(result); }
[Fact] public void TestNonGBlockResetsCountAndReturnsFalse() { var obj = new Method_id_478(); var matrix = new string[4, 3]; matrix[2, 1] = "G"; matrix[1, 1] = "R"; var result = obj.CheckingBlocksPlusSizeNorth(matrix, 3, 1, 0, 2, 0, 0); Assert.False(result); }
[Fact] public void TestAllGCountNotEqualSizeReturnsFalse() { var obj = new Method_id_478(); var matrix = new string[4, 3]; matrix[2, 1] = "G"; matrix[1, 1] = "G"; var result = obj.CheckingBlocksPlusSizeNorth(matrix, 3, 1, 1, 3, 0, 0); Assert.False(result); }
[Fact] public void TestEndpointGreaterThanStartpointSkipsLoopAndReturnsTrueWhenSizeEqualsCount() { var obj = new Method_id_478(); var matrix = new string[4, 3]; var result = obj.CheckingBlocksPlusSizeNorth(matrix, 1, 1, 3, 2, 2, 0); Assert.True(result); }
[Fact] public void TestEndpointGreaterThanStartpointSkipsLoopAndReturnsFalseWhenSizeDiffers() { var obj = new Method_id_478(); var matrix = new string[4, 3]; var result = obj.CheckingBlocksPlusSizeNorth(matrix, 1, 1, 3, 2, 0, 0); Assert.False(result); }

    }
}
