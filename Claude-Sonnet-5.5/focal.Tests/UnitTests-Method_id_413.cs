using Xunit;

namespace focal.Tests
{
    public class Method_id_413Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleStringReturnsWholeString() { var lines = new List<string> { "abc" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("abc", result); }
[Fact] public void TestShortestStringNotFirstReturnsCommonSubstring() { var lines = new List<string> { "abcdef", "bcd", "xbcdy" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("bcd", result); }
[Fact] public void TestNoCommonSubstringReturnsError() { var lines = new List<string> { "abc", "def" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("ERROR", result); }
[Fact] public void TestEmptyFirstStringReturnsError() { var lines = new List<string> { "", "abc" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("ERROR", result); }
[Fact] public void TestPartialCommonSubstringReturnsShorterMatch() { var lines = new List<string> { "abcd", "cdxx", "zcd" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("cd", result); }
[Fact] public void TestEqualStringsReturnsFullString() { var lines = new List<string> { "abc", "abc" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("abc", result); }
[Fact] public void TestCommonSubstringFoundAtLaterIndexOfShortest() { var lines = new List<string> { "xxabcyy", "zzab", "qabw" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("ab", result); }
[Fact] public void TestSingleCharacterCommonSubstring() { var lines = new List<string> { "abc", "xcy", "zzc" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("c", result); }

    }
}
