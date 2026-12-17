using Xunit;

namespace focal.Tests
{
    public class Method_id_298Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_298.GetAllSubstringsOp(input); Assert.Equal("", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_298.GetAllSubstringsOp(input)); }
[Fact] public void TestSingleCharacterReturnsCharacterWithNewline() { string input = "a"; string result = Method_id_298.GetAllSubstringsOp(input); Assert.Equal("a\n", result); }
[Fact] public void TestTwoDistinctCharactersReturnsAllSubstrings() { string input = "ab"; string result = Method_id_298.GetAllSubstringsOp(input); string[] lines = result.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries); Assert.EndsWith("\n", result); Assert.Equal(3, lines.Length); Assert.Contains("a", lines); Assert.Contains("b", lines); Assert.Contains("ab", lines); }
[Fact] public void TestRepeatedCharactersReturnsUniqueSubstrings() { string input = "aa"; string result = Method_id_298.GetAllSubstringsOp(input); string[] lines = result.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(2, lines.Length); Assert.Contains("a", lines); Assert.Contains("aa", lines); }
[Fact] public void TestThreeDistinctCharactersReturnsSixSubstrings() { string input = "abc"; string result = Method_id_298.GetAllSubstringsOp(input); string[] lines = result.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(6, lines.Length); Assert.Contains("a", lines); Assert.Contains("b", lines); Assert.Contains("c", lines); Assert.Contains("ab", lines); Assert.Contains("bc", lines); Assert.Contains("abc", lines); }

    }
}
