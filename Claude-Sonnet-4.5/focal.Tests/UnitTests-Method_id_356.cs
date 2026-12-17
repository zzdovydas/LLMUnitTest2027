using Xunit;

namespace focal.Tests
{
    public class Method_id_356Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyPatternReturnsZero() { var text = "hello world"; var pattern = ""; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestNullPatternReturnsZero() { var text = "hello world"; string pattern = null; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestPatternLongerThan31CharactersThrowsArgumentException() { var text = "some text"; var pattern = "12345678901234567890123456789012"; Assert.Throws<ArgumentException>(() => Method_id_356.FindExactPattern(text, pattern)); }
[Fact] internal void TestExactPatternFoundAtBeginning() { var text = "hello world"; var pattern = "hello"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestExactPatternFoundInMiddle() { var text = "hello world"; var pattern = "world"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(6, result); }
[Fact] internal void TestExactPatternFoundAtEnd() { var text = "hello world"; var pattern = "rld"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(8, result); }
[Fact] internal void TestPatternNotFound() { var text = "hello world"; var pattern = "xyz"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] internal void TestSingleCharacterPatternFound() { var text = "abcdef"; var pattern = "c"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(2, result); }
[Fact] internal void TestSingleCharacterPatternNotFound() { var text = "abcdef"; var pattern = "z"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] internal void TestPatternEqualsText() { var text = "test"; var pattern = "test"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestPatternLongerThanText() { var text = "hi"; var pattern = "hello"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] internal void TestEmptyText() { var text = ""; var pattern = "test"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] internal void TestPatternWith31Characters() { var text = "abcdefghijklmnopqrstuvwxyz12345test"; var pattern = "abcdefghijklmnopqrstuvwxyz12345"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestRepeatingCharactersInPattern() { var text = "aaaaabaaaa"; var pattern = "aaaaa"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestRepeatingCharactersInPatternFoundLater() { var text = "aabaaaaa"; var pattern = "aaaaa"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(3, result); }
[Fact] internal void TestPartialMatchNotReturned() { var text = "abcabd"; var pattern = "abcabc"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] internal void TestSpecialCharactersInPattern() { var text = "hello!world"; var pattern = "!"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(5, result); }
[Fact] internal void TestMultipleOccurrencesReturnsFirst() { var text = "ababab"; var pattern = "ab"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestCaseSensitiveSearch() { var text = "Hello World"; var pattern = "hello"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(-1, result); }
[Fact] internal void TestNumbersInPattern() { var text = "abc123def"; var pattern = "123"; var result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(3, result); }

    }
}
