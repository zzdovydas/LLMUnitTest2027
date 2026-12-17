using Xunit;

namespace focal.Tests
{
    public class Method_id_409Tests
    {
        // Generated tests will be inserted below.
[Fact] public void TestNullSubstringThrowsArgumentNullException() { string s = "abc"; string sub = null; Assert.Throws<ArgumentNullException>(() => Method_id_409.SubstringPositions(s, sub)); }
[Fact] public void TestEmptyMainStringReturnsEmptyArray() { string s = ""; string sub = "a"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Empty(result); }
[Fact] public void TestSubstringNotFoundReturnsEmptyArray() { string s = "hello"; string sub = "x"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Empty(result); }
[Fact] public void TestSubstringFoundOnceReturnsSinglePosition() { string s = "apple"; string sub = "ppl"; int[] expected = new int[] { 1 }; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestSubstringFoundMultipleTimesReturnsAllPositions() { string s = "ababab"; string sub = "ab"; int[] expected = new int[] { 0, 2, 4 }; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestSubstringAtBeginningReturnsZero() { string s = "watermelon"; string sub = "water"; int[] expected = new int[] { 0 }; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestSubstringAtEndReturnsCorrectPosition() { string s = "hello world"; string sub = "world"; int[] expected = new int[] { 6 }; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestSubstringIsMainStringReturnsZero() { string s = "test"; string sub = "test"; int[] expected = new int[] { 0 }; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestSubstringLongerThanMainStringReturnsEmptyArray() { string s = "short"; string sub = "longer"; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Empty(result); }
[Fact] public void TestOverlappingSubstrings() { string s = "aaaaa"; string sub = "aa"; int[] expected = new int[] { 0, 1, 2, 3 }; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(expected, result); }
[Fact] public void TestNonOverlappingSubstrings() { string s = "banana"; string sub = "na"; int[] expected = new int[] { 2, 4 }; int[] result = Method_id_409.SubstringPositions(s, sub); Assert.Equal(expected, result); }

    }
}
