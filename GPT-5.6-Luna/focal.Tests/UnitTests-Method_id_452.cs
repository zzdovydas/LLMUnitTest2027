using Xunit;

namespace focal.Tests
{
    public class Method_id_452Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyInputsReturnEmptyString() { var first = ""; var second = ""; var result = Method_id_452.common(first, second); Assert.Equal("", result); }
[Fact] void TestEmptyFirstInputWithNonEmptySecondReturnsEmptyString() { var first = ""; var second = "abc"; var result = Method_id_452.common(first, second); Assert.Equal("", result); }
[Fact] void TestEmptySecondInputWithNonEmptyFirstReturnsEmptyString() { var first = "abc"; var second = ""; var result = Method_id_452.common(first, second); Assert.Equal("", result); }
[Fact] void TestNonMatchingCharactersReturnEmptyString() { var first = "abc"; var second = "xyz"; var result = Method_id_452.common(first, second); Assert.Equal("", result); }
[Fact] void TestSingleCommonCharacterIsReturned() { var first = "abc"; var second = "xby"; var result = Method_id_452.common(first, second); Assert.Equal("b", result); }
[Fact] void TestDuplicateCharactersAreReturnedOnlyOnce() { var first = "aab"; var second = "aaaa"; var result = Method_id_452.common(first, second); Assert.Equal("a", result); }
[Fact] void TestMultipleCommonCharactersAreReturnedWithoutDuplicates() { var first = "abc"; var second = "cbaabc"; var result = Method_id_452.common(first, second); Assert.Equal(3, result.Length); Assert.True(result.IndexOf('a') >= 0); Assert.True(result.IndexOf('b') >= 0); Assert.True(result.IndexOf('c') >= 0); }
[Fact] void TestMatchingIsCaseSensitive() { var first = "a"; var second = "A"; var result = Method_id_452.common(first, second); Assert.Equal("", result); }
[Fact] void TestNullFirstInputThrowsNullReferenceException() { string first = null; var second = "abc"; Assert.Throws<NullReferenceException>(() => Method_id_452.common(first, second)); }
[Fact] void TestNullSecondInputThrowsNullReferenceException() { var first = "abc"; string second = null; Assert.Throws<NullReferenceException>(() => Method_id_452.common(first, second)); }

    }
}
