using Xunit;

namespace focal.Tests
{
    public class Method_id_413Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullLinesThrowsNullReferenceException() { var lines = (System.Collections.Generic.List<string>)null; var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_413.CommonSubstring(lines)); Assert.NotNull(exception); }
[Fact] public void TestEmptyLinesThrowsArgumentOutOfRangeException() { var lines = new System.Collections.Generic.List<string>(); var exception = Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_413.CommonSubstring(lines)); Assert.NotNull(exception); }
[Fact] public void TestNullElementThrowsNullReferenceException() { var lines = new System.Collections.Generic.List<string> { "abc", null }; var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_413.CommonSubstring(lines)); Assert.NotNull(exception); }
[Fact] public void TestSingleLineReturnsWholeLine() { var lines = new System.Collections.Generic.List<string> { "hello" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("hello", result); }
[Fact] public void TestEmptyShortestLineReturnsError() { var lines = new System.Collections.Generic.List<string> { "abc", "" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("ERROR", result); }
[Fact] public void TestNoCommonSubstringReturnsError() { var lines = new System.Collections.Generic.List<string> { "abc", "def" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("ERROR", result); }
[Fact] public void TestSingleCharacterCommonSubstringIsReturned() { var lines = new System.Collections.Generic.List<string> { "ab", "bc" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("b", result); }
[Fact] public void TestRejectsCandidatesBeforeFindingCommonSubstring() { var lines = new System.Collections.Generic.List<string> { "zzabczz", "qqabcqq", "abxabc" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("abc", result); }
[Fact] public void TestFindsLongestSubstringUsingShortestLine() { var lines = new System.Collections.Generic.List<string> { "xxbananaxx", "bananayy", "banana" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("banana", result); }
[Fact] public void TestRejectsCandidateAfterEarlierLineMatches() { var lines = new System.Collections.Generic.List<string> { "abc", "abc", "def" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("ERROR", result); }
[Fact] public void TestSelectsLastShortestLine() { var lines = new System.Collections.Generic.List<string> { "abcdef", "abc", "a" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("a", result); }
[Fact] public void TestFindsOverlappingLongestSubstring() { var lines = new System.Collections.Generic.List<string> { "ababa", "babab" }; var result = Method_id_413.CommonSubstring(lines); Assert.Equal("abab", result); }

    }
}
