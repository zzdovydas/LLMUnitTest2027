using Xunit;

namespace focal.Tests
{
    public class Method_id_302Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPatternFoundAtBeginning() { var instance = new Method_id_302(); string text = "hello world"; string pattern = "hello"; int result = instance.BruteSearch(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestPatternFoundAtEnd() { var instance = new Method_id_302(); string text = "hello world"; string pattern = "world"; int result = instance.BruteSearch(text, pattern); Assert.Equal(6, result); }
[Fact] internal void TestPatternFoundInMiddle() { var instance = new Method_id_302(); string text = "abcdefgh"; string pattern = "cde"; int result = instance.BruteSearch(text, pattern); Assert.Equal(2, result); }
[Fact] internal void TestPatternNotFound() { var instance = new Method_id_302(); string text = "hello world"; string pattern = "xyz"; int result = instance.BruteSearch(text, pattern); Assert.Equal(-1, result); }
[Fact] internal void TestPatternSameAsText() { var instance = new Method_id_302(); string text = "test"; string pattern = "test"; int result = instance.BruteSearch(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestEmptyPattern() { var instance = new Method_id_302(); string text = "hello"; string pattern = ""; int result = instance.BruteSearch(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestEmptyText() { var instance = new Method_id_302(); string text = ""; string pattern = "a"; int result = instance.BruteSearch(text, pattern); Assert.Equal(-1, result); }
[Fact] internal void TestBothEmpty() { var instance = new Method_id_302(); string text = ""; string pattern = ""; int result = instance.BruteSearch(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestPatternLongerThanText() { var instance = new Method_id_302(); string text = "hi"; string pattern = "hello"; int result = instance.BruteSearch(text, pattern); Assert.Equal(-1, result); }
[Fact] internal void TestSingleCharacterMatch() { var instance = new Method_id_302(); string text = "a"; string pattern = "a"; int result = instance.BruteSearch(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestSingleCharacterNoMatch() { var instance = new Method_id_302(); string text = "a"; string pattern = "b"; int result = instance.BruteSearch(text, pattern); Assert.Equal(-1, result); }
[Fact] internal void TestPartialMatchThenFullMatch() { var instance = new Method_id_302(); string text = "ababcab"; string pattern = "abc"; int result = instance.BruteSearch(text, pattern); Assert.Equal(2, result); }
[Fact] internal void TestRepeatingPattern() { var instance = new Method_id_302(); string text = "aaaaaaa"; string pattern = "aaa"; int result = instance.BruteSearch(text, pattern); Assert.Equal(0, result); }
[Fact] internal void TestPatternAtLastPossiblePosition() { var instance = new Method_id_302(); string text = "abcde"; string pattern = "de"; int result = instance.BruteSearch(text, pattern); Assert.Equal(3, result); }
[Fact] internal void TestMultiplePartialMatches() { var instance = new Method_id_302(); string text = "aaab"; string pattern = "aab"; int result = instance.BruteSearch(text, pattern); Assert.Equal(1, result); }

    }
}
