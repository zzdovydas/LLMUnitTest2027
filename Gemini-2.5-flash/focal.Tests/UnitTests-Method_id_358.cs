using Xunit;

namespace focal.Tests
{
    public class Method_id_358Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindLongestPrefixSuffixValuesThrowsNullReferenceExceptionForNullInput() { Method_id_358 instance = new Method_id_358(); Assert.Throws<NullReferenceException>(() => instance.FindLongestPrefixSuffixValues(null)); }
[Fact] public void FindLongestPrefixSuffixValuesReturnsEmptyArrayForEmptyString() { Method_id_358 instance = new Method_id_358(); string pat = ""; int[] expected = new int[0]; int[] actual = instance.FindLongestPrefixSuffixValues(pat); Assert.Equal(expected, actual); }
[Fact] public void FindLongestPrefixSuffixValuesReturnsZeroForSingleCharacterString() { Method_id_358 instance = new Method_id_358(); string pat = "a"; int[] expected = {0}; int[] actual = instance.FindLongestPrefixSuffixValues(pat); Assert.Equal(expected, actual); }
[Fact] public void FindLongestPrefixSuffixValuesHandlesAllSameCharacters() { Method_id_358 instance = new Method_id_358(); string pat = "aaaaa"; int[] expected = {0, 1, 2, 3, 4}; int[] actual = instance.FindLongestPrefixSuffixValues(pat); Assert.Equal(expected, actual); }
[Fact] public void FindLongestPrefixSuffixValuesHandlesNoCommonPrefixSuffix() { Method_id_358 instance = new Method_id_358(); string pat = "abcde"; int[] expected = {0, 0, 0, 0, 0}; int[] actual = instance.FindLongestPrefixSuffixValues(pat); Assert.Equal(expected, actual); }
[Fact] public void FindLongestPrefixSuffixValuesHandlesSimpleRepeatingPattern() { Method_id_358 instance = new Method_id_358(); string pat = "ababa"; int[] expected = {0, 0, 1, 2, 3}; int[] actual = instance.FindLongestPrefixSuffixValues(pat); Assert.Equal(expected, actual); }
[Fact] public void FindLongestPrefixSuffixValuesHandlesLenResetToZero() { Method_id_358 instance = new Method_id_358(); string pat = "aaab"; int[] expected = {0, 1, 2, 0}; int[] actual = instance.FindLongestPrefixSuffixValues(pat); Assert.Equal(expected, actual); }
[Fact] public void FindLongestPrefixSuffixValuesHandlesLenResetToNonZero() { Method_id_358 instance = new Method_id_358(); string pat = "abcabce"; int[] expected = {0, 0, 0, 1, 2, 3, 0}; int[] actual = instance.FindLongestPrefixSuffixValues(pat); Assert.Equal(expected, actual); }
[Fact] public void FindLongestPrefixSuffixValuesHandlesMixedPattern() { Method_id_358 instance = new Method_id_358(); string pat = "abacaba"; int[] expected = {0, 0, 1, 0, 1, 2, 3}; int[] actual = instance.FindLongestPrefixSuffixValues(pat); Assert.Equal(expected, actual); }

    }
}
