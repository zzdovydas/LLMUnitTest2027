using Xunit;

namespace focal.Tests
{
    public class Method_id_298Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmpty() { string result = Method_id_298.GetAllSubstringsOp(""); Assert.Equal("", result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_298.GetAllSubstringsOp(null)); }
[Fact] public void TestSingleCharReturnsCharAndNewline() { string result = Method_id_298.GetAllSubstringsOp("x"); Assert.Equal("x\n", result); }
[Fact] public void TestMultiCharReturnsAllDistinctSubstrings() { string result = Method_id_298.GetAllSubstringsOp("aba"); string[] parts = result.Split('\n'); Assert.Equal(6, parts.Length); Assert.Contains("a", parts); Assert.Contains("b", parts); Assert.Contains("ab", parts); Assert.Contains("ba", parts); Assert.Contains("aba", parts); }
[Fact] public void TestSameCharsReturnsUniqueSubstrings() { string result = Method_id_298.GetAllSubstringsOp("aaa"); string[] parts = result.Split('\n'); Assert.Equal(4, parts.Length); Assert.Contains("a", parts); Assert.Contains("aa", parts); Assert.Contains("aaa", parts); }

    }
}
