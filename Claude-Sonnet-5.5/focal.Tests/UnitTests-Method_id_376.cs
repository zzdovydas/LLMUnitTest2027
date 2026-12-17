using Xunit;

namespace focal.Tests
{
    public class Method_id_376Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRecurseRZeroAddsSingleEmptyList() { var n = new List<int> { 1, 2, 3 }; var prefix = new List<int>(); var indices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 0, false, 0, prefix, indices, result); Assert.Single(result); Assert.Empty(result[0]); }
[Fact] public void TestRecurseCombinationsWithoutRepetition() { var n = new List<int> { 1, 2, 3 }; var prefix = new List<int>(); var indices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 2, false, 0, prefix, indices, result); Assert.Equal(3, result.Count); Assert.Equal(new List<int> { 1, 2 }, result[0]); Assert.Equal(new List<int> { 1, 3 }, result[1]); Assert.Equal(new List<int> { 2, 3 }, result[2]); }
[Fact] public void TestRecurseCombinationsWithRepetition() { var n = new List<int> { 1, 2 }; var prefix = new List<int>(); var indices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 2, true, 0, prefix, indices, result); Assert.Equal(3, result.Count); Assert.Equal(new List<int> { 1, 1 }, result[0]); Assert.Equal(new List<int> { 1, 2 }, result[1]); Assert.Equal(new List<int> { 2, 2 }, result[2]); }
[Fact] public void TestRecurseEmptyInputReturnsNoResults() { var n = new List<int>(); var prefix = new List<int>(); var indices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 2, false, 0, prefix, indices, result); Assert.Empty(result); }
[Fact] public void TestRecurseRGreaterThanCountWithoutRepetitionReturnsNoResults() { var n = new List<int> { 1, 2 }; var prefix = new List<int>(); var indices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 3, false, 0, prefix, indices, result); Assert.Empty(result); }
[Fact] public void TestRecurseStartIndexSkipsEarlierElements() { var n = new List<int> { 1, 2, 3 }; var prefix = new List<int>(); var indices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 1, false, 1, prefix, indices, result); Assert.Equal(2, result.Count); Assert.Equal(new List<int> { 2 }, result[0]); Assert.Equal(new List<int> { 3 }, result[1]); }
[Fact] public void TestRecursePrefixAndIndicesRestoredAfterCall() { var n = new List<int> { 1, 2, 3 }; var prefix = new List<int>(); var indices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 2, true, 0, prefix, indices, result); Assert.Empty(prefix); Assert.Empty(indices); Assert.Equal(6, result.Count); }
[Fact] public void TestRecurseResultListsAreCopies() { var n = new List<int> { 1, 2 }; var prefix = new List<int>(); var indices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 1, false, 0, prefix, indices, result); Assert.Equal(2, result.Count); Assert.NotSame(prefix, result[0]); Assert.Equal(new List<int> { 1 }, result[0]); Assert.Equal(new List<int> { 2 }, result[1]); }

    }
}
