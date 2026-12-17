using Xunit;

namespace focal.Tests
{
    public class Method_id_376Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRecurseWithNoRepetitionSingleElement() { var n = new List<int> { 1 }; var prefix = new List<int>(); var prefixIndices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 1, false, 0, prefix, prefixIndices, result); Assert.Single(result); Assert.Equal(1, result[0][0]); }
[Fact] public void TestRecurseWithRepetitionSingleElement() { var n = new List<int> { 1 }; var prefix = new List<int>(); var prefixIndices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 2, true, 0, prefix, prefixIndices, result); Assert.Single(result); Assert.Equal(new List<int>{1, 1}, result[0]); }
[Fact] public void TestRecurseWithMultipleElementsNoRepetition() { var n = new List<int> { 1, 2 }; var prefix = new List<int>(); var prefixIndices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 2, false, 0, prefix, prefixIndices, result); Assert.Single(result); Assert.Equal(new List<int>{1, 2}, result[0]); }
[Fact] public void TestRecurseWithMultipleElementsWithRepetition() { var n = new List<int> { 1, 2 }; var prefix = new List<int>(); var prefixIndices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 2, true, 0, prefix, prefixIndices, result); Assert.Equal(3, result.Count); Assert.Contains(result, l => l.SequenceEqual(new List<int>{1, 1})); Assert.Contains(result, l => l.SequenceEqual(new List<int>{1, 2})); Assert.Contains(result, l => l.SequenceEqual(new List<int>{2, 2})); }
[Fact] public void TestRecursePrefixAlreadyAtTargetLength() { var n = new List<int> { 1, 2, 3 }; var prefix = new List<int> { 3, 2 }; var prefixIndices = new HashSet<int> { 2, 1 }; var result = new List<List<int>>(); Method_id_376.Recurse(n, 2, false, 0, prefix, prefixIndices, result); Assert.Single(result); Assert.Equal(new List<int> { 3, 2 }, result[0]); }
[Fact] public void TestRecurseEmptyInputList() { var n = new List<int>(); var prefix = new List<int>(); var prefixIndices = new HashSet<int>(); var result = new List<List<int>>(); Method_id_376.Recurse(n, 1, false, 0, prefix, prefixIndices, result); Assert.Empty(result); }
[Fact] public void TestRecursePrefixIndicesPruningWorks() { var n = new List<int> { 1, 2, 3 }; var prefix = new List<int> { 1 }; var prefixIndices = new HashSet<int> { 0 }; var result = new List<List<int>>(); Method_id_376.Recurse(n, 2, false, 0, prefix, prefixIndices, result); Assert.Contains(result, l => l.SequenceEqual(new List<int> { 1, 2 })); Assert.Contains(result, l => l.SequenceEqual(new List<int> { 1, 3 })); }

    }
}
