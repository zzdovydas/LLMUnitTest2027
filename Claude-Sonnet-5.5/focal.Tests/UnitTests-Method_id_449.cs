using Xunit;

namespace focal.Tests
{
    public class Method_id_449Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAnagramStringsReturnsTrue() { string s1 = "listen"; string s2 = "silent"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] public void TestNonAnagramStringsReturnsFalse() { string s1 = "hello"; string s2 = "world"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] public void TestDifferentCaseAnagramReturnsTrue() { string s1 = "Listen"; string s2 = "SILENT"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] public void TestBothEmptyStringsReturnsTrue() { string s1 = ""; string s2 = ""; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.True(result); }
[Fact] public void TestDifferentLengthStringsReturnsFalse() { string s1 = "abc"; string s2 = "abcd"; bool result = Method_id_449.CheckIfAnagram(s1, s2); Assert.False(result); }
[Fact] public void TestNullFirstStringThrowsNullReferenceException() { string s1 = null; string s2 = "abc"; Assert.Throws<NullReferenceException>(() => Method_id_449.CheckIfAnagram(s1, s2)); }
[Fact] public void TestNullSecondStringThrowsNullReferenceException() { string s1 = "abc"; string s2 = null; Assert.Throws<NullReferenceException>(() => Method_id_449.CheckIfAnagram(s1, s2)); }

    }
}
