using Xunit;

namespace focal.Tests
{
    public class Method_id_302Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPatternFoundAtBeginning() { Method_id_302 instance = new Method_id_302(); string T = "abcdef"; string P = "abc"; int expected = 0; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestPatternFoundInMiddle() { Method_id_302 instance = new Method_id_302(); string T = "abcdef"; string P = "cde"; int expected = 2; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestPatternFoundAtEnd() { Method_id_302 instance = new Method_id_302(); string T = "abcdef"; string P = "def"; int expected = 3; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestPatternNotFoundSimple() { Method_id_302 instance = new Method_id_302(); string T = "abcdef"; string P = "xyz"; int expected = -1; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestPatternNotFoundPartialMatch() { Method_id_302 instance = new Method_id_302(); string T = "abcef"; string P = "abcd"; int expected = -1; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyTextAndNonEmptyPatternReturnsMinusOne() { Method_id_302 instance = new Method_id_302(); string T = ""; string P = "abc"; int expected = -1; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyPatternAndEmptyTextReturnsZero() { Method_id_302 instance = new Method_id_302(); string T = ""; string P = ""; int expected = 0; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyPatternAndNonEmptyTextReturnsZero() { Method_id_302 instance = new Method_id_302(); string T = "abc"; string P = ""; int expected = 0; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestTextShorterThanPatternReturnsMinusOne() { Method_id_302 instance = new Method_id_302(); string T = "abc"; string P = "abcd"; int expected = -1; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestSingleCharacterMatch() { Method_id_302 instance = new Method_id_302(); string T = "a"; string P = "a"; int expected = 0; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestSingleCharacterMismatch() { Method_id_302 instance = new Method_id_302(); string T = "a"; string P = "b"; int expected = -1; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestFirstOccurrenceOfDuplicatePatternFound() { Method_id_302 instance = new Method_id_302(); string T = "ababab"; string P = "aba"; int expected = 0; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestPatternFoundEntireText() { Method_id_302 instance = new Method_id_302(); string T = "pattern"; string P = "pattern"; int expected = 0; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestPatternNotFoundSameLength() { Method_id_302 instance = new Method_id_302(); string T = "pattern"; string P = "mismatch"; int expected = -1; int actual = instance.BruteSearch(T, P); Assert.Equal(expected, actual); }
[Fact] public void TestNullTextThrowsNullReferenceException() { Method_id_302 instance = new Method_id_302(); string T = null; string P = "abc"; Assert.Throws<NullReferenceException>(() => instance.BruteSearch(T, P)); }
[Fact] public void TestNullPatternThrowsNullReferenceException() { Method_id_302 instance = new Method_id_302(); string T = "abc"; string P = null; Assert.Throws<NullReferenceException>(() => instance.BruteSearch(T, P)); }

    }
}
