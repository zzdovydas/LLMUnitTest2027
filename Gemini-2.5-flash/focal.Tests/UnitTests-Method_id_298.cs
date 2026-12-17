using Xunit;

namespace focal.Tests
{
    public class Method_id_298Tests
    {
        // Generated tests will be inserted below.
[Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string expected = ""; string actual = Method_id_298.GetAllSubstringsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestSingleCharacterStringReturnsCorrectSubstring() { string input = "a"; string expected = "a\n"; string actual = Method_id_298.GetAllSubstringsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithUniqueCharactersReturnsAllSubstrings() { string input = "abc"; HashSet<string> expectedSubstrings = new HashSet<string> { "a", "b", "c", "ab", "bc", "abc" }; string actualResult = Method_id_298.GetAllSubstringsOp(input); HashSet<string> actualSubstrings = new HashSet<string>(actualResult.TrimEnd('\n').Split('\n')); Assert.Equal(expectedSubstrings, actualSubstrings); }
[Fact] public void TestStringWithDuplicateCharactersReturnsUniqueSubstrings() { string input = "aaa"; HashSet<string> expectedSubstrings = new HashSet<string> { "a", "aa", "aaa" }; string actualResult = Method_id_298.GetAllSubstringsOp(input); HashSet<string> actualSubstrings = new HashSet<string>(actualResult.TrimEnd('\n').Split('\n')); Assert.Equal(expectedSubstrings, actualSubstrings); }
[Fact] public void TestStringWithRepeatedPatternReturnsCorrectSubstrings() { string input = "aba"; HashSet<string> expectedSubstrings = new HashSet<string> { "a", "b", "ab", "ba", "aba" }; string actualResult = Method_id_298.GetAllSubstringsOp(input); HashSet<string> actualSubstrings = new HashSet<string>(actualResult.TrimEnd('\n').Split('\n')); Assert.Equal(expectedSubstrings, actualSubstrings); }

    }
}
