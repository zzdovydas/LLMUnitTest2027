using Xunit;

namespace focal.Tests
{
    public class Method_id_452Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCommonCharactersReturnsUniqueCommon() { string str1 = "hello"; string str2 = "world"; string result = Method_id_452.common(str1, str2); Assert.Equal("lo", string.Concat(result.OrderBy(c => c))); Assert.Equal(2, result.Length); }
[Fact] public void TestNoCommonCharactersReturnsEmpty() { string result = Method_id_452.common("abc", "xyz"); Assert.Equal("", result); }
[Fact] public void TestEmptyFirstStringReturnsEmpty() { string result = Method_id_452.common("", "abc"); Assert.Equal("", result); }
[Fact] public void TestEmptySecondStringReturnsEmpty() { string result = Method_id_452.common("abc", ""); Assert.Equal("", result); }
[Fact] public void TestBothEmptyReturnsEmpty() { string result = Method_id_452.common("", ""); Assert.Equal("", result); }
[Fact] public void TestDuplicateCharactersReturnedOnce() { string result = Method_id_452.common("aabbcc", "aaabbb"); Assert.Equal("ab", string.Concat(result.OrderBy(c => c))); Assert.Equal(2, result.Length); }
[Fact] public void TestIdenticalStringsReturnsAllUniqueCharacters() { string result = Method_id_452.common("abc", "abc"); Assert.Equal("abc", string.Concat(result.OrderBy(c => c))); }
[Fact] public void TestCaseSensitivity() { string result = Method_id_452.common("Abc", "aBC"); Assert.Equal("", result); }
[Fact] public void TestNullFirstStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_452.common(null, "abc")); }
[Fact] public void TestNullSecondStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_452.common("abc", null)); }

    }
}
