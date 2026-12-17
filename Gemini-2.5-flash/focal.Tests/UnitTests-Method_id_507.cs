using Xunit;

namespace focal.Tests
{
    public class Method_id_507Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ReconstructPathBasicPath() { Method_id_507 instance = new Method_id_507(); int start = 1; int goal = 3; Dictionary<int, int> cameFrom = new Dictionary<int, int> { {3, 2}, {2, 1} }; List<int> expectedPath = new List<int> {1, 2, 3}; List<int> actualPath = instance.ReconstructPath(start, goal, cameFrom); Assert.Equal(expectedPath, actualPath); }
[Fact] public void ReconstructPathStartEqualsGoal() { Method_id_507 instance = new Method_id_507(); int start = 5; int goal = 5; Dictionary<int, int> cameFrom = new Dictionary<int, int>(); List<int> expectedPath = new List<int> {5}; List<int> actualPath = instance.ReconstructPath(start, goal, cameFrom); Assert.Equal(expectedPath, actualPath); }
[Fact] public void ReconstructPathTwoNodePath() { Method_id_507 instance = new Method_id_507(); int start = 10; int goal = 20; Dictionary<int, int> cameFrom = new Dictionary<int, int> { {20, 10} }; List<int> expectedPath = new List<int> {10, 20}; List<int> actualPath = instance.ReconstructPath(start, goal, cameFrom); Assert.Equal(expectedPath, actualPath); }
[Fact] public void ReconstructPathLongerPath() { Method_id_507 instance = new Method_id_507(); int start = 1; int goal = 2; Dictionary<int, int> cameFrom = new Dictionary<int, int> { {2, 7}, {7, 3}, {3, 5}, {5, 1} }; List<int> expectedPath = new List<int> {1, 5, 3, 7, 2}; List<int> actualPath = instance.ReconstructPath(start, goal, cameFrom); Assert.Equal(expectedPath, actualPath); }

    }
}
