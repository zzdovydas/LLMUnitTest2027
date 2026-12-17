using Xunit;

namespace focal.Tests
{
    public class Method_id_298Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyInputReturnsEmptyString() { var result = Method_id_298.GetAllSubstringsOp(""); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterInputReturnsCorrectSubstring() { var result = Method_id_298.GetAllSubstringsOp("a"); Assert.Equal("a\n", result); }
[Fact] public void TestMultipleCharacterInputReturnsAllSubstrings() { var input = "ab"; var result = Method_id_298.GetAllSubstringsOp(input); var substrings = result.Split(new[]{'\n'}, StringSplitOptions.RemoveEmptyEntries); var expected = new HashSet<string>{"a", "ab", "b"}; Assert.Equal(expected, new HashSet<string>(substrings)); }
[Fact] public void TestDuplicateCharactersInputReturnsUniqueSubstrings() { var input = "aa"; var result = Method_id_298.GetAllSubstringsOp(input); var substrings = result.Split(new[]{'\n'}, StringSplitOptions.RemoveEmptyEntries); var expected = new HashSet<string>{"a", "aa"}; Assert.Equal(expected, new HashSet<string>(substrings)); }
[Fact] public void TestLongerStringReturnsAllUniqueSubstrings() { var input = "abc"; var result = Method_id_298.GetAllSubstringsOp(input); var substrings = result.Split(new[]{'\n'}, StringSplitOptions.RemoveEmptyEntries); var expected = new HashSet<string>{"a", "ab", "abc", "b", "bc", "c"}; Assert.Equal(expected, new HashSet<string>(substrings)); }

    }
}
