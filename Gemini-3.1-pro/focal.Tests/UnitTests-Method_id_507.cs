using Xunit;

namespace focal.Tests
{
    public class Method_id_507Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestStartEqualsGoalReturnsListWithOneElement() { var instance = new Method_id_507(); int start = 5; int goal = 5; var cameFrom = new Dictionary<int, int>(); var result = instance.ReconstructPath(start, goal, cameFrom); Assert.Equal(1, result.Count); Assert.Equal(5, result[0]); }
[Fact] public void TestValidPathReturnsReconstructedPath() { var instance = new Method_id_507(); int start = 10; int goal = 30; var cameFrom = new Dictionary<int, int> { { 30, 20 }, { 20, 10 } }; var result = instance.ReconstructPath(start, goal, cameFrom); Assert.Equal(3, result.Count); Assert.Equal(10, result[0]); Assert.Equal(20, result[1]); Assert.Equal(30, result[2]); }
[Fact] public void TestPathWithMissingNodeThrowsKeyNotFoundException() { var instance = new Method_id_507(); int start = 1; int goal = 4; var cameFrom = new Dictionary<int, int> { { 4, 3 } }; Assert.Throws<KeyNotFoundException>(() => instance.ReconstructPath(start, goal, cameFrom)); }

    }
}
