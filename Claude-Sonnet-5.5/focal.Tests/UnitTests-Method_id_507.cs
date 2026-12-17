using Xunit;

namespace focal.Tests
{
    public class Method_id_507Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestStartEqualsGoalReturnsSingleElementPath() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int>(); var result = instance.ReconstructPath(1, 1, cameFrom); Assert.Equal(new List<int> { 1 }, result); }
[Fact] public void TestSimpleLinearPathReturnsOrderedPath() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int> { { 2, 1 }, { 3, 2 }, { 4, 3 } }; var result = instance.ReconstructPath(1, 4, cameFrom); Assert.Equal(new List<int> { 1, 2, 3, 4 }, result); }
[Fact] public void TestSingleStepPathReturnsStartAndGoal() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int> { { 5, 3 } }; var result = instance.ReconstructPath(3, 5, cameFrom); Assert.Equal(new List<int> { 3, 5 }, result); }
[Fact] public void TestMissingKeyThrowsKeyNotFoundException() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int> { { 3, 2 } }; Assert.Throws<KeyNotFoundException>(() => instance.ReconstructPath(1, 3, cameFrom)); }
[Fact] public void TestEmptyDictionaryWithDifferentStartAndGoalThrowsKeyNotFoundException() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int>(); Assert.Throws<KeyNotFoundException>(() => instance.ReconstructPath(1, 2, cameFrom)); }
[Fact] public void TestNonSequentialPathReturnsCorrectOrder() { var instance = new Method_id_507(); var cameFrom = new Dictionary<int, int> { { 10, 7 }, { 7, 20 }, { 20, 0 } }; var result = instance.ReconstructPath(0, 10, cameFrom); Assert.Equal(new List<int> { 0, 20, 7, 10 }, result); }
[Fact] public void TestNullDictionaryThrowsNullReferenceExceptionWhenStartDiffersFromGoal() { var instance = new Method_id_507(); Assert.Throws<NullReferenceException>(() => instance.ReconstructPath(1, 2, null)); }

    }
}
