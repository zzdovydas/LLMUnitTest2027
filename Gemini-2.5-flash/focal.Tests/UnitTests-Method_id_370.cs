using Xunit;

namespace focal.Tests
{
    public class Method_id_370Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsSelf() { var word = ""; var expected = new List<string> { "" }; var actual = Method_id_370.GetEveryUniquePermutation(word); Assert.Equal(expected.OrderBy(s => s), actual.OrderBy(s => s)); }
[Fact] public void TestSingleCharacterStringReturnsSelf() { var word = "a"; var expected = new List<string> { "a" }; var actual = Method_id_370.GetEveryUniquePermutation(word); Assert.Equal(expected.OrderBy(s => s), actual.OrderBy(s => s)); }
[Fact] public void TestTwoUniqueCharactersReturnsCorrectPermutations() { var word = "ab"; var expected = new List<string> { "ab", "ba" }; var actual = Method_id_370.GetEveryUniquePermutation(word); Assert.Equal(expected.Count, actual.Count); Assert.Equal(expected.OrderBy(s => s), actual.OrderBy(s => s)); }
[Fact] public void TestThreeUniqueCharactersReturnsAllPermutations() { var word = "abc"; var expected = new List<string> { "abc", "acb", "bac", "bca", "cab", "cba" }; var actual = Method_id_370.GetEveryUniquePermutation(word); Assert.Equal(expected.Count, actual.Count); Assert.Equal(expected.OrderBy(s => s), actual.OrderBy(s => s)); }
[Fact] public void TestStringWithDuplicateCharactersReturnsUniquePermutations() { var word = "aab"; var expected = new List<string> { "aab", "aba", "baa" }; var actual = Method_id_370.GetEveryUniquePermutation(word); Assert.Equal(expected.Count, actual.Count); Assert.Equal(expected.OrderBy(s => s), actual.OrderBy(s => s)); }
[Fact] public void TestStringWithAllSameCharactersReturnsSinglePermutation() { var word = "aaa"; var expected = new List<string> { "aaa" }; var actual = Method_id_370.GetEveryUniquePermutation(word); Assert.Equal(expected.Count, actual.Count); Assert.Equal(expected.OrderBy(s => s), actual.OrderBy(s => s)); }

    }
}
