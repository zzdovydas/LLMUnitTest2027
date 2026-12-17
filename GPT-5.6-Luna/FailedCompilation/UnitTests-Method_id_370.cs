using Xunit;

namespace focal.Tests
{
    public class Method_id_370Tests
    {
        // Generated tests will be inserted below.
        class MethodId370EmptyWordTests
{
    [Fact]
    void TestEmptyWordReturnsSingleEmptyPermutation()
    {
        var word = "";
        var result = Method_id_370.GetEveryUniquePermutation(word);
        Assert.Single(result);
        Assert.Equal("", result[0]);
    }
}
class MethodId370SingleCharacterTests
{
    [Fact]
    void TestSingleCharacterWordReturnsThatCharacter()
    {
        var word = "a";
        var result = Method_id_370.GetEveryUniquePermutation(word);
        Assert.Single(result);
        Assert.Equal(word, result[0]);
    }
}
class MethodId370TwoCharacterTests
{
    [Fact]
    void TestTwoDistinctCharactersReturnBothPermutations()
    {
        var word = "ab";
        var result = Method_id_370.GetEveryUniquePermutation(word);
        var expected = new[] { "ab", "ba" };
        Assert.Equal(expected.Length, result.Count);
        Assert.All(expected, permutation => Assert.Contains(permutation, result));
    }
}
class MethodId370DistinctCharacterTests
{
    [Fact]
    void TestDistinctCharactersReturnEveryPermutation()
    {
        var word = "abc";
        var result = Method_id_370.GetEveryUniquePermutation(word);
        var expected = new[] { "abc", "acb", "bac", "bca", "cab", "cba" };
        Assert.Equal(expected.Length, result.Count);
        Assert.All(expected, permutation => Assert.Contains(permutation, result));
    }
}
class MethodId370RepeatedCharacterTests
{
    [Fact]
    void TestRepeatedCharactersReturnOnlyUniquePermutations()
    {
        var word = "aab";
        var result = Method_id_370.GetEveryUniquePermutation(word);
        var expected = new[] { "aab", "aba", "baa" };
        Assert.Equal(expected.Length, result.Count);
        Assert.All(expected, permutation => Assert.Contains(permutation, result));
    }
}
class MethodId370IdenticalCharacterTests
{
    [Fact]
    void TestIdenticalCharactersReturnOneUniquePermutation()
    {
        var word = "aaa";
        var result = Method_id_370.GetEveryUniquePermutation(word);
        Assert.Single(result);
        Assert.Equal("aaa", result[0]);
    }
}
class MethodId370NullInputTests
{
    [Fact]
    void TestNullWordThrowsNullReferenceException()
    {
        var word = (string)null;
        var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_370.GetEveryUniquePermutation(word));
        Assert.NotNull(exception);
    }
}

    }
}
