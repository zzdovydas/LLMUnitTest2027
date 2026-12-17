using Xunit;

namespace focal.Tests
{
    public class Method_id_449Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestAnagramsWithSameLettersDifferentCaseReturnsTrue() { string s1 = "Listen"; string s2 = "Silent"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] internal void TestAnagramsWithAllLowercaseReturnsTrue() { string s1 = "listen"; string s2 = "silent"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] internal void TestAnagramsWithAllUppercaseReturnsTrue() { string s1 = "LISTEN"; string s2 = "SILENT"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] internal void TestNonAnagramsReturnsFalse() { string s1 = "hello"; string s2 = "world"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] internal void TestEmptyStringsReturnsTrue() { string s1 = ""; string s2 = ""; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] internal void TestSingleCharacterAnagramReturnsTrue() { string s1 = "a"; string s2 = "A"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] internal void TestSingleCharacterNonAnagramReturnsFalse() { string s1 = "a"; string s2 = "b"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] internal void TestDifferentLengthStringsReturnsFalse() { string s1 = "abc"; string s2 = "abcd"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] internal void TestSameStringReturnsTrue() { string s1 = "test"; string s2 = "test"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] internal void TestStringsWithSpacesAndDifferentOrderReturnsTrue() { string s1 = "anagram"; string s2 = "nagaram"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] internal void TestStringsWithRepeatedCharactersAnagramReturnsTrue() { string s1 = "aabbcc"; string s2 = "abcabc"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] internal void TestStringsWithRepeatedCharactersNonAnagramReturnsFalse() { string s1 = "aabbcc"; string s2 = "aabbc"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }

    }
}
