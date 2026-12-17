using Xunit;

namespace focal.Tests
{
    public class Method_id_298Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<System.NullReferenceException>(() => Method_id_298.GetAllSubstringsOp(null)); }
[Fact] public void TestEmptyInputReturnsEmptyString() { var result = Method_id_298.GetAllSubstringsOp(string.Empty); Assert.Equal(string.Empty, result); }
[Fact] public void TestSingleCharacterInputReturnsCharacterWithTrailingNewline() { var result = Method_id_298.GetAllSubstringsOp("x"); Assert.Equal("x\n", result); }
[Fact] public void TestDistinctCharactersReturnAllUniqueSubstrings() { var result = Method_id_298.GetAllSubstringsOp("abc"); var substrings = result.Split(new[] { '\n' }, System.StringSplitOptions.RemoveEmptyEntries); Assert.Equal(6, substrings.Length); Assert.Contains("a", substrings); Assert.Contains("ab", substrings); Assert.Contains("abc", substrings); Assert.Contains("b", substrings); Assert.Contains("bc", substrings); Assert.Contains("c", substrings); }
[Fact] public void TestRepeatedCharactersReturnEachSubstringOnlyOnce() { var result = Method_id_298.GetAllSubstringsOp("aaa"); var substrings = result.Split(new[] { '\n' }, System.StringSplitOptions.RemoveEmptyEntries); Assert.Equal(3, substrings.Length); Assert.Contains("a", substrings); Assert.Contains("aa", substrings); Assert.Contains("aaa", substrings); }

    }
}
