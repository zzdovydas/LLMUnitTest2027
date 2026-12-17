using Xunit;

namespace focal.Tests
{
    public class Method_id_298Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_298.GetAllSubstringsOp(input); Assert.Equal("", result); }
[Fact] internal void TestSingleCharacterReturnsCharacterWithNewline() { string input = "a"; string result = Method_id_298.GetAllSubstringsOp(input); Assert.Equal("a\n", result); }
[Fact] internal void TestTwoCharactersReturnsAllSubstrings() { string input = "ab"; string result = Method_id_298.GetAllSubstringsOp(input); HashSet<string> substrings = new HashSet<string>(result.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)); Assert.Equal(3, substrings.Count); Assert.Contains("a", substrings); Assert.Contains("b", substrings); Assert.Contains("ab", substrings); }
[Fact] internal void TestThreeCharactersReturnsAllSubstrings() { string input = "abc"; string result = Method_id_298.GetAllSubstringsOp(input); HashSet<string> substrings = new HashSet<string>(result.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)); Assert.Equal(6, substrings.Count); Assert.Contains("a", substrings); Assert.Contains("b", substrings); Assert.Contains("c", substrings); Assert.Contains("ab", substrings); Assert.Contains("bc", substrings); Assert.Contains("abc", substrings); }
[Fact] internal void TestDuplicateCharactersReturnsUniqueSubstrings() { string input = "aa"; string result = Method_id_298.GetAllSubstringsOp(input); HashSet<string> substrings = new HashSet<string>(result.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)); Assert.Equal(2, substrings.Count); Assert.Contains("a", substrings); Assert.Contains("aa", substrings); }
[Fact] internal void TestLongerStringReturnsAllSubstrings() { string input = "abcd"; string result = Method_id_298.GetAllSubstringsOp(input); HashSet<string> substrings = new HashSet<string>(result.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)); Assert.Equal(10, substrings.Count); Assert.Contains("a", substrings); Assert.Contains("b", substrings); Assert.Contains("c", substrings); Assert.Contains("d", substrings); Assert.Contains("ab", substrings); Assert.Contains("bc", substrings); Assert.Contains("cd", substrings); Assert.Contains("abc", substrings); Assert.Contains("bcd", substrings); Assert.Contains("abcd", substrings); }
[Fact] internal void TestStringWithSpecialCharacters() { string input = "a@"; string result = Method_id_298.GetAllSubstringsOp(input); HashSet<string> substrings = new HashSet<string>(result.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)); Assert.Equal(3, substrings.Count); Assert.Contains("a", substrings); Assert.Contains("@", substrings); Assert.Contains("a@", substrings); }
[Fact] internal void TestStringWithNumbers() { string input = "12"; string result = Method_id_298.GetAllSubstringsOp(input); HashSet<string> substrings = new HashSet<string>(result.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)); Assert.Equal(3, substrings.Count); Assert.Contains("1", substrings); Assert.Contains("2", substrings); Assert.Contains("12", substrings); }

    }
}
