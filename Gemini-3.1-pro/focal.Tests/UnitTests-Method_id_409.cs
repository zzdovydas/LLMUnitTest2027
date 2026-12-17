using Xunit;

namespace focal.Tests
{
    public class Method_id_409Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleOccurrenceReturnsCorrectIndex() { string s = "hello world"; string sub = "world"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(new int[] { 6 }, result); }
[Fact] public void TestMultipleOccurrencesReturnsAllIndices() { string s = "abc abc abc"; string sub = "abc"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(new int[] { 0, 4, 8 }, result); }
[Fact] public void TestOverlappingOccurrencesReturnsAllIndices() { string s = "aaaa"; string sub = "aa"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(new int[] { 0, 1, 2 }, result); }
[Fact] public void TestNoOccurrenceReturnsEmptyArray() { string s = "hello"; string sub = "xyz"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Empty(result); }
[Fact] public void TestNullStringThrowsArgumentNullException() { string s = null; string sub = "a"; Assert.Throws<ArgumentNullException>(() => Method_id_409.SubstringPositions(s, sub)); }
[Fact] public void TestNullSubstringThrowsArgumentNullException() { string s = "hello"; string sub = null; Assert.Throws<ArgumentNullException>(() => Method_id_409.SubstringPositions(s, sub)); }

    }
}
