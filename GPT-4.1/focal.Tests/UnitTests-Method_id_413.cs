using Xunit;

namespace focal.Tests
{
    public class Method_id_413Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCommonSubstringAllStringsIdenticalReturnsWholeString() { var input = new List<string> { "abc", "abc", "abc" }; var result = Method_id_413.CommonSubstring(input); Assert.Equal("abc", result); }
[Fact] public void TestCommonSubstringAllStringsEmptyReturnsError() { var input = new List<string> { "", "", "" }; var result = Method_id_413.CommonSubstring(input); Assert.Equal("ERROR", result); }
[Fact] public void TestCommonSubstringNoCommonSubstringReturnsError() { var input = new List<string> { "abc", "def", "ghi" }; var result = Method_id_413.CommonSubstring(input); Assert.Equal("ERROR", result); }
[Fact] public void TestCommonSubstringLongestSubstringAtStart() { var input = new List<string> { "abcXYZ", "abcmno", "abc123" }; var result = Method_id_413.CommonSubstring(input); Assert.Equal("abc", result); }
[Fact] public void TestCommonSubstringLongestSubstringAtEnd() { var input = new List<string> { "123abc", "zxyabc", "!!abc" }; var result = Method_id_413.CommonSubstring(input); Assert.Equal("abc", result); }
[Fact] public void TestCommonSubstringSingleCharacterCommon() { var input = new List<string> { "abdef", "bdxy", "gbw" }; var result = Method_id_413.CommonSubstring(input); Assert.Equal("b", result); }
[Fact] public void TestCommonSubstringAllStringsSingleCharSame() { var input = new List<string> { "a", "a", "a" }; var result = Method_id_413.CommonSubstring(input); Assert.Equal("a", result); }
[Fact] public void TestCommonSubstringAllStringsSingleCharDifferentReturnsError() { var input = new List<string> { "a", "b", "c" }; var result = Method_id_413.CommonSubstring(input); Assert.Equal("ERROR", result); }
[Fact] public void TestCommonSubstringWithSubstringNotAtStartOrEnd() { var input = new List<string> { "xxABxx", "yyAByy", "zzABzz" }; var result = Method_id_413.CommonSubstring(input); Assert.Equal("AB", result); }
[Fact] public void TestCommonSubstringWithDifferentLengthStrings() { var input = new List<string> { "helloabcd", "abcdxy", "zabcdqwe" }; var result = Method_id_413.CommonSubstring(input); Assert.Equal("abcd", result); }

    }
}
