using Xunit;

namespace focal.Tests
{
    public class Method_id_449Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CheckIfAnagramReturnsTrueForStandardAnagrams() { string s1 = "listen"; string s2 = "silent"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] public void CheckIfAnagramReturnsTrueForMixedCaseAnagrams() { string s1 = "Anagram"; string s2 = "nagaram"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] public void CheckIfAnagramReturnsTrueForAnagramsWithSpaces() { string s1 = "a b c"; string s2 = "c b a"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] public void CheckIfAnagramReturnsFalseForNonAnagramsSameLength() { string s1 = "hello"; string s2 = "world"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] public void CheckIfAnagramReturnsFalseForNonAnagramsDifferentLength() { string s1 = "abc"; string s2 = "abcd"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] public void CheckIfAnagramReturnsTrueForTwoEmptyStrings() { string s1 = ""; string s2 = ""; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] public void CheckIfAnagramReturnsFalseForOneEmptyOneNonEmptyString() { string s1 = ""; string s2 = "a"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] public void CheckIfAnagramReturnsFalseForStringsWithDifferentCharacterCounts() { string s1 = "apple"; string s2 = "aple"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] public void CheckIfAnagramReturnsFalseForStringsWithSameCharactersButDifferentFrequencies() { string s1 = "aabb"; string s2 = "abab"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }

    }
}
