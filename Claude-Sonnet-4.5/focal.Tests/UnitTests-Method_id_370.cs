using Xunit;

namespace focal.Tests
{
    public class Method_id_370Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsSingleElementList() { var result = Method_id_370.GetEveryUniquePermutation(string.Empty); Assert.Single(result); Assert.Equal(string.Empty, result[0]); }
[Fact] internal void TestSingleCharacterReturnsSingleElementList() { var result = Method_id_370.GetEveryUniquePermutation("a"); Assert.Single(result); Assert.Equal("a", result[0]); }
[Fact] internal void TestTwoDistinctCharactersReturnsTwoPermutations() { var result = Method_id_370.GetEveryUniquePermutation("ab"); Assert.Equal(2, result.Count); Assert.Contains("ab", result); Assert.Contains("ba", result); }
[Fact] internal void TestTwoIdenticalCharactersReturnsSinglePermutation() { var result = Method_id_370.GetEveryUniquePermutation("aa"); Assert.Single(result); Assert.Equal("aa", result[0]); }
[Fact] internal void TestThreeDistinctCharactersReturnsSixPermutations() { var result = Method_id_370.GetEveryUniquePermutation("abc"); Assert.Equal(6, result.Count); Assert.Contains("abc", result); Assert.Contains("acb", result); Assert.Contains("bac", result); Assert.Contains("bca", result); Assert.Contains("cab", result); Assert.Contains("cba", result); }
[Fact] internal void TestThreeCharactersWithDuplicatesReturnsUniquePermutations() { var result = Method_id_370.GetEveryUniquePermutation("aab"); Assert.Equal(3, result.Count); Assert.Contains("aab", result); Assert.Contains("aba", result); Assert.Contains("baa", result); }
[Fact] internal void TestThreeIdenticalCharactersReturnsSinglePermutation() { var result = Method_id_370.GetEveryUniquePermutation("aaa"); Assert.Single(result); Assert.Equal("aaa", result[0]); }
[Fact] internal void TestFourCharactersWithMixedDuplicates() { var result = Method_id_370.GetEveryUniquePermutation("aabb"); Assert.Equal(6, result.Count); Assert.Contains("aabb", result); Assert.Contains("abab", result); Assert.Contains("abba", result); Assert.Contains("baab", result); Assert.Contains("baba", result); Assert.Contains("bbaa", result); }
[Fact] internal void TestWordWithSpecialCharacters() { var result = Method_id_370.GetEveryUniquePermutation("a!"); Assert.Equal(2, result.Count); Assert.Contains("a!", result); Assert.Contains("!a", result); }
[Fact] internal void TestWordWithNumbers() { var result = Method_id_370.GetEveryUniquePermutation("12"); Assert.Equal(2, result.Count); Assert.Contains("12", result); Assert.Contains("21", result); }

    }
}
