using Xunit;

namespace focal.Tests
{
    public class Method_id_449Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CheckIfAnagramTrueAnagramsSameCaseReturnsTrue() { string s1 = "listen"; string s2 = "silent"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] public void CheckIfAnagramTrueAnagramsDifferentCaseReturnsTrue() { string s1 = "Listen"; string s2 = "Silent"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] public void CheckIfAnagramFalseAnagramsReturnsFalse() { string s1 = "apple"; string s2 = "mango"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] public void CheckIfAnagramDifferentLengthsReturnsFalse() { string s1 = "a"; string s2 = "ab"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] public void CheckIfAnagramEmptyStringsReturnsTrue() { string s1 = ""; string s2 = ""; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] public void CheckIfAnagramNullString1ThrowsNullReferenceException() { string s1 = null; string s2 = "test"; Assert.Throws<NullReferenceException>(() => Method_id_449.CheckIfAnagram(s1, s2)); }
[Fact] public void CheckIfAnagramNullString2ThrowsNullReferenceException() { string s1 = "test"; string s2 = null; Assert.Throws<NullReferenceException>(() => Method_id_449.CheckIfAnagram(s1, s2)); }

    }
}
