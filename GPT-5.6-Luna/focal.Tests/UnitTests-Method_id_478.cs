using Xunit;

namespace focal.Tests
{
    public class Method_id_478Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEndpointBelowZeroReturnsFalse() { var method = new Method_id_478(); var matrix = new string[1, 1]; var result = method.CheckingBlocksPlusSizeNorth(matrix, 1, 0, -1, 0, 0, 99); Assert.False(result); }
[Fact] void TestStartingRowZeroReturnsFalse() { var method = new Method_id_478(); var matrix = new string[1, 1]; var result = method.CheckingBlocksPlusSizeNorth(matrix, 0, 0, 0, 0, 0, 99); Assert.False(result); }
[Fact] void TestAllNorthBlocksAreGReturnsTrue() { var method = new Method_id_478(); var matrix = new string[,] { { "G" }, { "G" }, { "G" } }; var result = method.CheckingBlocksPlusSizeNorth(matrix, 3, 0, 0, 3, 0, 99); Assert.True(result); }
[Fact] void TestNonGBlockAtFirstNorthPositionReturnsFalse() { var method = new Method_id_478(); var matrix = new string[,] { { "G" }, { "G" }, { "X" } }; var result = method.CheckingBlocksPlusSizeNorth(matrix, 3, 0, 0, 1, 0, 99); Assert.False(result); }
[Fact] void TestNonGBlockAfterMatchingNorthBlockReturnsFalse() { var method = new Method_id_478(); var matrix = new string[,] { { "G" }, { "X" }, { "G" } }; var result = method.CheckingBlocksPlusSizeNorth(matrix, 3, 0, 0, 2, 0, 99); Assert.False(result); }
[Fact] void TestLoopSkippedWhenStartingPointIsBelowEndpointAndCountMatchesSize() { var method = new Method_id_478(); var matrix = new string[1, 1]; var result = method.CheckingBlocksPlusSizeNorth(matrix, 1, 0, 2, 4, 4, 99); Assert.True(result); }
[Fact] void TestLoopSkippedWhenStartingPointIsBelowEndpointAndCountDiffersFromSize() { var method = new Method_id_478(); var matrix = new string[1, 1]; var result = method.CheckingBlocksPlusSizeNorth(matrix, 1, 0, 2, 1, 0, 99); Assert.False(result); }
[Fact] void TestNullMatrixThrowsNullReferenceException() { var method = new Method_id_478(); var result = Assert.Throws<System.NullReferenceException>(() => method.CheckingBlocksPlusSizeNorth(null, 1, 0, 0, 1, 0, 99)); Assert.NotNull(result); }
[Fact] void TestNullBlockThrowsNullReferenceException() { var method = new Method_id_478(); var matrix = new string[1, 1]; var result = Assert.Throws<System.NullReferenceException>(() => method.CheckingBlocksPlusSizeNorth(matrix, 1, 0, 0, 1, 0, 99)); Assert.NotNull(result); }

    }
}
