using Xunit;

namespace focal.Tests
{
    public class Method_id_370Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsListWithEmptyString() { var word = ""; var result = Method_id_370.GetEveryUniquePermutation(word); Assert.Single(result); Assert.Equal("", result[0]); }
[Fact] public void TestSingleCharacterReturnsListWithSameCharacter() { var word = "a"; var result = Method_id_370.GetEveryUniquePermutation(word); Assert.Single(result); Assert.Equal("a", result[0]); }
[Fact] public void TestTwoDistinctCharactersReturnsTwoPermutations() { var word = "ab"; var result = Method_id_370.GetEveryUniquePermutation(word); Assert.Equal(2, result.Count); Assert.Contains("ab", result); Assert.Contains("ba", result); }
[Fact] public void TestTwoIdenticalCharactersReturnsSinglePermutation() { var word = "aa"; var result = Method_id_370.GetEveryUniquePermutation(word); Assert.Single(result); Assert.Equal("aa", result[0]); }
[Fact] public void TestThreeDistinctCharactersReturnsSixPermutations() { var word = "abc"; var result = Method_id_370.GetEveryUniquePermutation(word); var expected = new List<string> { "abc", "acb", "bac", "bca", "cab", "cba" }; Assert.Equal(6, result.Count); Assert.Equal(expected.OrderBy(x => x).ToList(), result.OrderBy(x => x).ToList()); }
[Fact] public void TestThreeCharactersWithDuplicatesReturnsUniquePermutations() { var word = "aab"; var result = Method_id_370.GetEveryUniquePermutation(word); var expected = new List<string> { "aab", "aba", "baa" }; Assert.Equal(3, result.Count); Assert.Equal(expected.OrderBy(x => x).ToList(), result.OrderBy(x => x).ToList()); }
[Fact] public void TestFourDistinctCharactersReturnsTwentyFourUniquePermutations() { var word = "abcd"; var result = Method_id_370.GetEveryUniquePermutation(word); Assert.Equal(24, result.Count); Assert.Equal(24, result.Distinct().Count()); Assert.All(result, p => Assert.Equal(4, p.Length)); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_370.GetEveryUniquePermutation(null)); }

    }
}
