using Xunit;

namespace focal.Tests
{
    public class Method_id_507Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ReconstructPathWithDirectPathReturnsCorrectPath() {
    var method = new Method_id_507();
    var cameFrom = new Dictionary<int, int> { {2, 1} };
    int start = 1, goal = 2;
    var result = method.ReconstructPath(start, goal, cameFrom);
    Assert.Equal(new List<int> { 1, 2 }, result);
}
[Fact] public void ReconstructPathWithLongerPathReturnsCorrectPath() {
    var method = new Method_id_507();
    var cameFrom = new Dictionary<int, int> { {4, 3}, {3, 2}, {2, 1} };
    int start = 1, goal = 4;
    var result = method.ReconstructPath(start, goal, cameFrom);
    Assert.Equal(new List<int> { 1, 2, 3, 4 }, result);
}
[Fact] public void ReconstructPathWhenStartEqualsGoalReturnsSingleElementList() {
    var method = new Method_id_507();
    var cameFrom = new Dictionary<int, int>();
    int start = 5, goal = 5;
    var result = method.ReconstructPath(start, goal, cameFrom);
    Assert.Equal(new List<int> { 5 }, result);
}
[Fact] public void ReconstructPathWithMissingKeyThrowsKeyNotFoundException() {
    var method = new Method_id_507();
    var cameFrom = new Dictionary<int, int> { {2, 1} }; 
    int start = 1, goal = 3; // 3 does not exist in dictionary
    Assert.Throws<KeyNotFoundException>(() => method.ReconstructPath(start, goal, cameFrom));
}

    }
}
