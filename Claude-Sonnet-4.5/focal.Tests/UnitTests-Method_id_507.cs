using Xunit;

namespace focal.Tests
{
    public class Method_id_507Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSimplePathReconstructionReturnsCorrectPath() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int> { { 2, 1 }, { 3, 2 } }; var result = instance.ReconstructPath(1, 3, cameFrom); Assert.Equal(new List<int> { 1, 2, 3 }, result); }
[Fact] internal void TestStartEqualsGoalReturnsSingleElementPath() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int>(); var result = instance.ReconstructPath(5, 5, cameFrom); Assert.Equal(new List<int> { 5 }, result); }
[Fact] internal void TestLongerPathReconstructionReturnsCorrectPath() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int> { { 2, 1 }, { 3, 2 }, { 4, 3 }, { 5, 4 } }; var result = instance.ReconstructPath(1, 5, cameFrom); Assert.Equal(new List<int> { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestPathWithNonSequentialNodesReturnsCorrectPath() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int> { { 10, 5 }, { 20, 10 }, { 30, 20 } }; var result = instance.ReconstructPath(5, 30, cameFrom); Assert.Equal(new List<int> { 5, 10, 20, 30 }, result); }
[Fact] internal void TestDirectPathFromStartToGoalReturnsCorrectPath() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int> { { 100, 50 } }; var result = instance.ReconstructPath(50, 100, cameFrom); Assert.Equal(new List<int> { 50, 100 }, result); }
[Fact] internal void TestPathWithNegativeNodesReturnsCorrectPath() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int> { { 0, -5 }, { 5, 0 } }; var result = instance.ReconstructPath(-5, 5, cameFrom); Assert.Equal(new List<int> { -5, 0, 5 }, result); }

    }
}
