using Xunit;

namespace focal.Tests
{
    public class Method_id_370Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsSingleEmptyString() { var expected = new List<string> { "" }; var result = Method_id_370.GetEveryUniquePermutation(""); Assert.Equal(expected, result); }
[Fact] public void TestSingleCharacterReturnsSingleCharacter() { var expected = new List<string> { "a" }; var result = Method_id_370.GetEveryUniquePermutation("a"); Assert.Equal(expected, result); }
[Fact] public void TestTwoCharactersReturnsTwoPermutations() { var result = Method_id_370.GetEveryUniquePermutation("ab"); Assert.Equal(2, result.Count); Assert.Contains("ab", result); Assert.Contains("ba", result); }
[Fact] public void TestCharactersWithDuplicatesReturnsUniquePermutations() { var result = Method_id_370.GetEveryUniquePermutation("aba"); Assert.Equal(3, result.Count); Assert.Contains("aba", result); Assert.Contains("aab", result); Assert.Contains("baa", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_370.GetEveryUniquePermutation(null)); }

    }
}
