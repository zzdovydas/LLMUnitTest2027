using Xunit;

namespace focal.Tests
{
    public class Method_id_413Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCommonSubstringAllIdenticalReturnsFullString() { var lines = new System.Collections.Generic.List<string> { "test", "test", "test" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("test", result); }
[Fact] public void TestCommonSubstringNoCommonReturnsError() { var lines = new System.Collections.Generic.List<string> { "abc", "def", "ghi" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("ERROR", result); }
[Fact] public void TestCommonSubstringShortestInMiddleReturnsCommonSubstring() { var lines = new System.Collections.Generic.List<string> { "abcde", "bcd", "xbcdy" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("bcd", result); }
[Fact] public void TestCommonSubstringSingleStringReturnsString() { var lines = new System.Collections.Generic.List<string> { "single" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("single", result); }
[Fact] public void TestCommonSubstringPartialCommonReturnsCorrectSubstring() { var lines = new System.Collections.Generic.List<string> { "programming", "grammar", "diagram" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("gram", result); }
[Fact] public void TestCommonSubstringEmptyStringsReturnsError() { var lines = new System.Collections.Generic.List<string> { "", "", "" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("ERROR", result); }
[Fact] public void TestCommonSubstringEmptyListThrowsArgumentOutOfRangeException() { var lines = new System.Collections.Generic.List<string>(); Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_413.CommonSubstring(lines)); }

    }
}
