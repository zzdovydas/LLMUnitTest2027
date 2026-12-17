using Xunit;

namespace focal.Tests
{
    public class Method_id_376Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCombinationsWithoutRepetitionBasic() {
    List<int> n = new List<int> { 1, 2, 3 };
    int r = 2;
    bool withRepetition = false;
    List<List<int>> result = new List<List<int>>();
    List<int> prefix = new List<int>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 0, prefix, prefixIndices, result);

    List<List<int>> expected = new List<List<int>> {
        new List<int> { 1, 2 },
        new List<int> { 1, 3 },
        new List<int> { 2, 3 }
    };
    var sortedExpected = expected.OrderBy(l => string.Join(",", l.Select(x => x.ToString()))).ToList();
    var sortedActual = result.OrderBy(l => string.Join(",", l.Select(x => x.ToString()))).ToList();
    Assert.Equal(sortedExpected.Count, sortedActual.Count);
    for (int i = 0; i < sortedExpected.Count; i++)
    {
        Assert.True(sortedExpected[i].SequenceEqual(sortedActual[i]));
    }
}
[Fact] public void TestCombinationsWithRepetitionBasic() {
    List<int> n = new List<int> { 1, 2, 3 };
    int r = 2;
    bool withRepetition = true;
    List<List<int>> result = new List<List<int>>();
    List<int> prefix = new List<int>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 0, prefix, prefixIndices, result);

    List<List<int>> expected = new List<List<int>> {
        new List<int> { 1, 1 },
        new List<int> { 1, 2 },
        new List<int> { 1, 3 },
        new List<int> { 2, 2 },
        new List<int> { 2, 3 },
        new List<int> { 3, 3 }
    };
    var sortedExpected = expected.OrderBy(l => string.Join(",", l.Select(x => x.ToString()))).ToList();
    var sortedActual = result.OrderBy(l => string.Join(",", l.Select(x => x.ToString()))).ToList();
    Assert.Equal(sortedExpected.Count, sortedActual.Count);
    for (int i = 0; i < sortedExpected.Count; i++)
    {
        Assert.True(sortedExpected[i].SequenceEqual(sortedActual[i]));
    }
}
[Fact] public void TestCombinationsWhenRIsZero() {
    List<int> n = new List<int> { 1, 2, 3 };
    int r = 0;
    bool withRepetition = false;
    List<List<int>> result = new List<List<int>>();
    List<int> prefix = new List<int>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 0, prefix, prefixIndices, result);

    List<List<int>> expected = new List<List<int>> { new List<int>() };
    Assert.Single(result);
    Assert.True(result[0].Count == 0);
}
[Fact] public void TestCombinationsWithREqualsNCountWithoutRepetition() {
    List<string> n = new List<string> { "A", "B", "C" };
    int r = 3;
    bool withRepetition = false;
    List<List<string>> result = new List<List<string>>();
    List<string> prefix = new List<string>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 0, prefix, prefixIndices, result);

    List<List<string>> expected = new List<List<string>> { new List<string> { "A", "B", "C" } };
    Assert.Single(result);
    Assert.True(expected[0].SequenceEqual(result[0]));
}
[Fact] public void TestCombinationsWithREqualsNCountWithRepetition() {
    List<char> n = new List<char> { 'A', 'B' };
    int r = 2;
    bool withRepetition = true;
    List<List<char>> result = new List<List<char>>();
    List<char> prefix = new List<char>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 0, prefix, prefixIndices, result);

    List<List<char>> expected = new List<List<char>> {
        new List<char> { 'A', 'A' },
        new List<char> { 'A', 'B' },
        new List<char> { 'B', 'B' }
    };
    var sortedExpected = expected.OrderBy(l => string.Join(",", l.Select(x => x.ToString()))).ToList();
    var sortedActual = result.OrderBy(l => string.Join(",", l.Select(x => x.ToString()))).ToList();
    Assert.Equal(sortedExpected.Count, sortedActual.Count);
    for (int i = 0; i < sortedExpected.Count; i++)
    {
        Assert.True(sortedExpected[i].SequenceEqual(sortedActual[i]));
    }
}
[Fact] public void TestCombinationsWhenRIsGreaterThanNCountWithoutRepetition() {
    List<int> n = new List<int> { 1, 2 };
    int r = 3;
    bool withRepetition = false;
    List<List<int>> result = new List<List<int>>();
    List<int> prefix = new List<int>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 0, prefix, prefixIndices, result);

    Assert.Empty(result);
}
[Fact] public void TestCombinationsWhenNIsEmptyAndRIsZero() {
    List<int> n = new List<int>();
    int r = 0;
    bool withRepetition = false;
    List<List<int>> result = new List<List<int>>();
    List<int> prefix = new List<int>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 0, prefix, prefixIndices, result);

    List<List<int>> expected = new List<List<int>> { new List<int>() };
    Assert.Single(result);
    Assert.True(result[0].Count == 0);
}
[Fact] public void TestCombinationsWhenNIsEmptyAndRIsGreaterThanZero() {
    List<int> n = new List<int>();
    int r = 1;
    bool withRepetition = false;
    List<List<int>> result = new List<List<int>>();
    List<int> prefix = new List<int>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 0, prefix, prefixIndices, result);

    Assert.Empty(result);
}
[Fact] public void TestCombinationsStartingFromNonZeroK() {
    List<int> n = new List<int> { 1, 2, 3, 4 };
    int r = 2;
    bool withRepetition = false;
    List<List<int>> result = new List<List<int>>();
    List<int> prefix = new List<int>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 1, prefix, prefixIndices, result);

    List<List<int>> expected = new List<List<int>> {
        new List<int> { 2, 3 },
        new List<int> { 2, 4 },
        new List<int> { 3, 4 }
    };
    var sortedExpected = expected.OrderBy(l => string.Join(",", l.Select(x => x.ToString()))).ToList();
    var sortedActual = result.OrderBy(l => string.Join(",", l.Select(x => x.ToString()))).ToList();
    Assert.Equal(sortedExpected.Count, sortedActual.Count);
    for (int i = 0; i < sortedExpected.Count; i++)
    {
        Assert.True(sortedExpected[i].SequenceEqual(sortedActual[i]));
    }
}
[Fact] public void TestCombinationsWithOneElementInput() {
    List<int> n = new List<int> { 10 };
    int r = 1;
    bool withRepetition = true;
    List<List<int>> result = new List<List<int>>();
    List<int> prefix = new List<int>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 0, prefix, prefixIndices, result);

    List<List<int>> expected = new List<List<int>> { new List<int> { 10 } };
    Assert.Single(result);
    Assert.True(expected[0].SequenceEqual(result[0]));
}
[Fact] public void TestCombinationsWithDifferentTypesFloat() {
    List<float> n = new List<float> { 1.1f, 2.2f };
    int r = 2;
    bool withRepetition = true;
    List<List<float>> result = new List<List<float>>();
    List<float> prefix = new List<float>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 0, prefix, prefixIndices, result);

    List<List<float>> expected = new List<List<float>> {
        new List<float> { 1.1f, 1.1f },
        new List<float> { 1.1f, 2.2f },
        new List<float> { 2.2f, 2.2f }
    };
    var sortedExpected = expected.OrderBy(l => string.Join(",", l.Select(x => x.ToString(CultureInfo.InvariantCulture)))).ToList();
    var sortedActual = result.OrderBy(l => string.Join(",", l.Select(x => x.ToString(CultureInfo.InvariantCulture)))).ToList();
    Assert.Equal(sortedExpected.Count, sortedActual.Count);
    for (int i = 0; i < sortedExpected.Count; i++)
    {
        Assert.True(sortedExpected[i].SequenceEqual(sortedActual[i]));
    }
}
[Fact] public void TestPathsWhereKIsTooLarge() {
    List<int> n = new List<int> { 1, 2 };
    int r = 1;
    bool withRepetition = false;
    List<List<int>> result = new List<List<int>>();
    List<int> prefix = new List<int>();
    HashSet<int> prefixIndices = new HashSet<int>();

    Method_id_376.Recurse(n, r, withRepetition, 2, prefix, prefixIndices, result);

    Assert.Empty(result);
}

    }
}
