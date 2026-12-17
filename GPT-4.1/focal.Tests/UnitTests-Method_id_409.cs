using Xunit;

namespace focal.Tests
{
    public class Method_id_409Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SubstringPositionsWithNoMatchReturnsEmptyArray() { var result = Method_id_409.SubstringPositions("hello world", "xyz"); Assert.Empty(result); }
[Fact] public void SubstringPositionsWithSingleOccurrenceReturnsPosition() { var result = Method_id_409.SubstringPositions("abcde", "bcd"); Assert.Equal(new[] { 1 }, result); }
[Fact] public void SubstringPositionsWithMultipleOccurrencesReturnsAllPositions() { var result = Method_id_409.SubstringPositions("abcabcabc", "abc"); Assert.Equal(new[] { 0, 3, 6 }, result); }
[Fact] public void SubstringPositionsWithOverlappingSubstringsDoesNotIncludeOverlaps() { var result = Method_id_409.SubstringPositions("aaa", "aa"); Assert.Equal(new[] { 0, 1 }, result); }
[Fact] public void SubstringPositionsWithExactMatchReturnsZero() { var result = Method_id_409.SubstringPositions("foo", "foo"); Assert.Equal(new[] { 0 }, result); }
[Fact] public void SubstringPositionsWithEmptySubstringReturnsAllPositions() { var result = Method_id_409.SubstringPositions("abc", ""); Assert.Equal(new[] { 0, 1, 2, 3 }, result); }
[Fact] public void SubstringPositionsWithEmptyInputStringReturnsEmptyOrOneForEmptySub() { var result = Method_id_409.SubstringPositions("", "x"); Assert.Empty(result); }
[Fact] public void SubstringPositionsWithBothEmptyStringsReturnsZero() { var result = Method_id_409.SubstringPositions("", ""); Assert.Equal(new[] { 0 }, result); }

    }
}
