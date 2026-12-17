using Xunit;

namespace focal.Tests
{
    public class Method_id_409Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMultipleMatchesReturnsAllPositions() { string s = "abcabcabc"; string sub = "abc"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(new int[] { 0, 3, 6 }, result); }
[Fact] public void TestNoMatchReturnsEmptyArray() { string s = "hello world"; string sub = "xyz"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Empty(result); }
[Fact] public void TestSingleMatchReturnsSinglePosition() { string s = "hello world"; string sub = "world"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(new int[] { 6 }, result); }
[Fact] public void TestOverlappingMatchesReturnsAllStartPositions() { string s = "aaa"; string sub = "aa"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(new int[] { 0, 1 }, result); }
[Fact] public void TestSingleCharacterAtEndReturnsLastIndex() { string s = "abca"; string sub = "a"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(new int[] { 0, 3 }, result); }
[Fact] public void TestEmptySourceStringReturnsEmptyArray() { string s = ""; string sub = "a"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Empty(result); }
[Fact] public void TestEmptySubstringThrowsArgumentOutOfRangeException() { string s = "abc"; string sub = ""; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_409.SubstringPositions(s, sub)); }
[Fact] public void TestNullSubstringThrowsArgumentNullException() { string s = "abc"; string sub = null; Assert.Throws<ArgumentNullException>(() => Method_id_409.SubstringPositions(s, sub)); }
[Fact] public void TestNullSourceThrowsNullReferenceException() { string s = null; string sub = "a"; Assert.Throws<NullReferenceException>(() => Method_id_409.SubstringPositions(s, sub)); }

    }
}
