using Xunit;

namespace focal.Tests
{
    public class Method_id_370Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleCharacterReturnsSelf() { var result = Method_id_370.GetEveryUniquePermutation("a"); Assert.Single(result); Assert.Contains("a", result); }
[Fact] public void TestTwoDifferentCharactersReturnsBothPermutations() { var result = Method_id_370.GetEveryUniquePermutation("ab"); Assert.Equal(2, result.Count); Assert.Contains("ab", result); Assert.Contains("ba", result); }
[Fact] public void TestEmptyStringReturnsEmptyString() { var result = Method_id_370.GetEveryUniquePermutation(""); Assert.Single(result); Assert.Equal("", result.First()); }
[Fact] public void TestRepeatedCharactersRemovesDuplicates() { var result = Method_id_370.GetEveryUniquePermutation("aa"); Assert.Single(result); Assert.Equal("aa", result.First()); }
[Fact] public void TestThreeDistinctCharactersReturnsAllPermutations() { var result = Method_id_370.GetEveryUniquePermutation("abc"); Assert.Equal(6, result.Count); Assert.Contains("abc", result); Assert.Contains("acb", result); Assert.Contains("bac", result); Assert.Contains("bca", result); Assert.Contains("cab", result); Assert.Contains("cba", result); }
[Fact] public void TestWordWithSomeDuplicateLetters() { var result = Method_id_370.GetEveryUniquePermutation("aab"); Assert.Equal(3, result.Count); Assert.Contains("aab", result); Assert.Contains("aba", result); Assert.Contains("baa", result); }

    }
}
