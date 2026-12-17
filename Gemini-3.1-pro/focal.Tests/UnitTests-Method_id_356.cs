using Xunit;

namespace focal.Tests
{
    public class Method_id_356Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyPatternReturnsZero() { string text = "Hello, World!"; string pattern = ""; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestNullPatternReturnsZero() { string text = "Hello, World!"; string pattern = null; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestPatternLengthGreaterThan31ThrowsArgumentException() { string text = "Some text"; string pattern = new string('a', 32); Assert.Throws<ArgumentException>(() => Method_id_356.FindExactPattern(text, pattern)); }
[Fact] public void TestExactMatchFoundReturnsCorrectIndex() { string text = "Hello, World!"; string pattern = "World"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(7, result); }
[Fact] public void TestMatchNotFoundReturnsNegativeOne() { string text = "Hello, World!"; string pattern = "Earth"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] public void TestEmptyTextReturnsNegativeOne() { string text = ""; string pattern = "abc"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] public void TestMatchAtBeginningReturnsZero() { string text = "Hello, World!"; string pattern = "Hello"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestMatchAtEndReturnsCorrectIndex() { string text = "Hello, World!"; string pattern = "!"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(12, result); }
[Fact] public void TestPatternLengthExactly31ReturnsCorrectIndex() { string text = "1234567890123456789012345678901x"; string pattern = "1234567890123456789012345678901"; int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }

    }
}
