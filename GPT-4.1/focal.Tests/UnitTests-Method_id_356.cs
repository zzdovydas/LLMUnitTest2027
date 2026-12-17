using Xunit;

namespace focal.Tests
{
    public class Method_id_356Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyPatternReturnsZero() { var result = Method_id_356.FindExactPattern("abcde", ""); Assert.Equal(0, result); }
[Fact] public void TestPatternLongerThan31ThrowsArgumentException() { Assert.Throws<ArgumentException>(() => Method_id_356.FindExactPattern("abcdefghij", new string('a', 32))); }
[Fact] public void TestPatternFoundReturnsCorrectIndex() { var result = Method_id_356.FindExactPattern("abcdefg", "cde"); Assert.Equal(2, result); }
[Fact] public void TestPatternNotFoundReturnsMinusOne() { var result = Method_id_356.FindExactPattern("abcdefg", "xyz"); Assert.Equal(-1, result); }
[Fact] public void TestPatternEqualsTextReturnsZero() { var result = Method_id_356.FindExactPattern("pattern", "pattern"); Assert.Equal(0, result); }
[Fact] public void TestPatternLongerThanTextReturnsMinusOne() { var result = Method_id_356.FindExactPattern("abc", "abcd"); Assert.Equal(-1, result); }
[Fact] public void TestNullTextThrowsArgumentNullException() { Assert.Throws<ArgumentNullException>(() => Method_id_356.FindExactPattern(null, "abc")); }
[Fact] public void TestNullPatternReturnsZero() { var result = Method_id_356.FindExactPattern("abcdef", null); Assert.Equal(0, result); }
[Fact] public void TestMultipleOccurrencesReturnsFirstIndex() { var result = Method_id_356.FindExactPattern("abcabcabc", "bca"); Assert.Equal(1, result); }

    }
}
