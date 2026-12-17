using Xunit;

namespace focal.Tests
{
    public class Method_id_507Tests
    {
        // Generated tests will be inserted below.
        [Xunit.Fact] void ReconstructPathWhenStartEqualsGoalReturnsSingleElement() { var sut = new Method_id_507(); var cameFrom = new System.Collections.Generic.Dictionary<int, int>(); var result = sut.ReconstructPath(5, 5, cameFrom); Xunit.Assert.Equal(new[] { 5 }, result); }
[Xunit.Fact] void ReconstructPathWhenGoalDirectlyFollowsStartReturnsOrderedPath() { var sut = new Method_id_507(); var cameFrom = new System.Collections.Generic.Dictionary<int, int> { [2] = 1 }; var result = sut.ReconstructPath(1, 2, cameFrom); Xunit.Assert.Equal(new[] { 1, 2 }, result); }
[Xunit.Fact] void ReconstructPathWithMultiplePredecessorsReturnsCompleteOrderedPath() { var sut = new Method_id_507(); var cameFrom = new System.Collections.Generic.Dictionary<int, int> { [4] = 3, [3] = 2, [2] = 1 }; var result = sut.ReconstructPath(1, 4, cameFrom); Xunit.Assert.Equal(new[] { 1, 2, 3, 4 }, result); }
[Xunit.Fact] void ReconstructPathWhenPredecessorIsMissingThrowsKeyNotFoundException() { var sut = new Method_id_507(); var cameFrom = new System.Collections.Generic.Dictionary<int, int> { [3] = 2 }; Xunit.Assert.Throws<System.Collections.Generic.KeyNotFoundException>(() => sut.ReconstructPath(1, 3, cameFrom)); }
[Xunit.Fact] void ReconstructPathWithNullDictionaryAndDifferentStartAndGoalThrowsNullReferenceException() { var sut = new Method_id_507(); Xunit.Assert.Throws<System.NullReferenceException>(() => sut.ReconstructPath(1, 2, null)); }

    }
}
