using Xunit;

namespace focal.Tests
{
    public class Method_id_376Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRecurseWithoutRepetition() { var n = new List<int> { 1, 2, 3 }; var result = new List<List<int>>(); var prefix = new List<int>(); var prefixIndices = new HashSet<int>(); Method_id_376.Recurse(n, 2, false, 0, prefix, prefixIndices, result); Assert.Equal(3, result.Count); Assert.Equal(new List<int> { 1, 2 }, result[0]); Assert.Equal(new List<int> { 1, 3 }, result[1]); Assert.Equal(new List<int> { 2, 3 }, result[2]); }
[Fact] public void TestRecurseWithRepetition() { var n = new List<int> { 1, 2 }; var result = new List<List<int>>(); var prefix = new List<int>(); var prefixIndices = new HashSet<int>(); Method_id_376.Recurse(n, 2, true, 0, prefix, prefixIndices, result); Assert.Equal(3, result.Count); Assert.Equal(new List<int> { 1, 1 }, result[0]); Assert.Equal(new List<int> { 1, 2 }, result[1]); Assert.Equal(new List<int> { 2, 2 }, result[2]); }
[Fact] public void TestRecursePrefixCountEqualsR() { var n = new List<int> { 1, 2 }; var result = new List<List<int>>(); var prefix = new List<int> { 1, 2 }; var prefixIndices = new HashSet<int> { 0, 1 }; Method_id_376.Recurse(n, 2, false, 0, prefix, prefixIndices, result); Assert.Single(result); Assert.Equal(new List<int> { 1, 2 }, result[0]); }
[Fact] public void TestRecurseEmptyN() { var n = new List<int>(); var result = new List<List<int>>(); var prefix = new List<int>(); var prefixIndices = new HashSet<int>(); Method_id_376.Recurse(n, 1, false, 0, prefix, prefixIndices, result); Assert.Empty(result); }

    }
}
