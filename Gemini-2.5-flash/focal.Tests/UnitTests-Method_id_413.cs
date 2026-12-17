using Xunit;

namespace focal.Tests
{
    public class Method_id_413Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullListThrowsNullReferenceException() { Assert.Throws<System.NullReferenceException>(() => Method_id_413.CommonSubstring(null)); }
[Fact] public void TestEmptyListThrowsArgumentOutOfRangeException() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string>(); Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_413.CommonSubstring(lines)); }
[Fact] public void TestSingleStringListReturnsThatString() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "hello" }; string expected = "hello"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestNoCommonSubstringReturnsError() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "abc", "def", "ghi" }; string expected = "ERROR"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestCommonSubstringBasicCase() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "abcde", "bcdef", "cdefg" }; string expected = "cde"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestCommonSubstringShortestIsLast() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "longeststring", "commonstring", "string" }; string expected = "string"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestCommonSubstringWithIdenticalStrings() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "hello", "hello", "hello" }; string expected = "hello"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestCommonSubstringWithOneEmptyStringReturnsError() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "abc", "", "def" }; string expected = "ERROR"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestCommonSubstringAllEmptyStringsReturnsError() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "", "", "" }; string expected = "ERROR"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestCommonSubstringPartialMatch() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "flower", "flow", "flight" }; string expected = "fl"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestCommonSubstringComplexCase() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "abcdefgh", "abcefgh", "abxyefgh" }; string expected = "efgh"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestCommonSubstringWithNumbersAndSymbols() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "a1b2c3d", "x1b2y3z", "1b2345" }; string expected = "1b2"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestCommonSubstringLongStringsSameShortest() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "thisisalongstring1", "thisisalongstring2", "thisisalongstring3" }; string expected = "thisisalongstring"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }
[Fact] public void TestCommonSubstringLongStringsDifferentShortest() { System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string> { "verylongstringwithcommonpart", "shortercommonpart", "evenlongerstringwithcommonpart" }; string expected = "commonpart"; string actual = Method_id_413.CommonSubstring(lines); Assert.Equal(expected, actual); }

    }
}
