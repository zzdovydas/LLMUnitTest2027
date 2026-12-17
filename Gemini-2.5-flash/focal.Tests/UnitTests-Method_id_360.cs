using Xunit;

namespace focal.Tests
{
    public class Method_id_360Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindAllOccurrencesEmptyTextEmptyPatternThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_360.FindAllOccurrences("", "")); }
[Fact] public void TestFindAllOccurrencesEmptyTextNonEmptyPatternReturnsEmptyList() { string text = ""; string pattern = "a"; List<int> expected = new List<int>(); List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesNoMatchReturnsEmptyList() { string text = "hello"; string pattern = "xyz"; List<int> expected = new List<int>(); List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesPatternLongerThanTextReturnsEmptyList() { string text = "abc"; string pattern = "abcd"; List<int> expected = new List<int>(); List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesSingleMatchAtStart() { string text = "pattern test"; string pattern = "pattern"; List<int> expected = new List<int> { 0 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesSingleMatchInMiddle() { string text = "hello world"; string pattern = "world"; List<int> expected = new List<int> { 6 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesSingleMatchAtEnd() { string text = "test pattern"; string pattern = "pattern"; List<int> expected = new List<int> { 5 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesSingleCharMatch() { string text = "a"; string pattern = "a"; List<int> expected = new List<int> { 0 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesSingleCharMatchInMiddle() { string text = "abc"; string pattern = "b"; List<int> expected = new List<int> { 1 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesMultipleNonOverlappingMatches() { string text = "ababab"; string pattern = "ab"; List<int> expected = new List<int> { 0, 2, 4 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesMultipleOverlappingMatches() { string text = "aaaaa"; string pattern = "aaa"; List<int> expected = new List<int> { 0, 1, 2 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesComplexTextAndPattern() { string text = "Mississippi"; string pattern = "iss"; List<int> expected = new List<int> { 1, 4 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesWithSpecialCharacters() { string text = "!@#$%^&!@#$%^&"; string pattern = "!@#"; List<int> expected = new List<int> { 0, 7 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesWithNumbers() { string text = "1234512345"; string pattern = "345"; List<int> expected = new List<int> { 2, 7 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesLongStringMultipleMatches() { string text = new string('x', 500) + "abc" + new string('x', 500) + "abc" + new string('x', 500); string pattern = "abc"; List<int> expected = new List<int> { 500, 1003 }; List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesVeryLongStringSingleCharPattern() { string text = new string('a', 1000); string pattern = "a"; List<int> expected = Enumerable.Range(0, 1000).ToList(); List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }
[Fact] public void TestFindAllOccurrencesVeryLongStringNoMatch() { string text = new string('a', 1000) + 'b'; string pattern = "c"; List<int> expected = new List<int>(); List<int> actual = Method_id_360.FindAllOccurrences(text, pattern); Assert.Equal(expected, actual); }

    }
}
