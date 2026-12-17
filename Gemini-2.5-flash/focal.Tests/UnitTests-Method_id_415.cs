using Xunit;

namespace focal.Tests
{
    public class Method_id_415Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { string pattern = null; Assert.Throws<NullReferenceException>(() => Method_id_415.PrefixFunction(pattern)); }
[Fact] public void TestEmptyStringReturnsEmptyArray() { string pattern = ""; int[] expected = new int[0]; int[] actual = Method_id_415.PrefixFunction(pattern); Assert.Equal(expected, actual); }
[Fact] public void TestSingleCharacterStringReturnsAllZeros() { string pattern = "a"; int[] expected = {0}; int[] actual = Method_id_415.PrefixFunction(pattern); Assert.Equal(expected, actual); }
[Fact] public void TestAllIdenticalCharactersReturnsIncreasingSequence() { string pattern = "aaaaa"; int[] expected = {0, 1, 2, 3, 4}; int[] actual = Method_id_415.PrefixFunction(pattern); Assert.Equal(expected, actual); }
[Fact] public void TestNoRepeatingPrefixSuffixReturnsAllZeros() { string pattern = "abcde"; int[] expected = {0, 0, 0, 0, 0}; int[] actual = Method_id_415.PrefixFunction(pattern); Assert.Equal(expected, actual); }
[Fact] public void TestSimpleRepeatingPatternAbaba() { string pattern = "ababa"; int[] expected = {0, 0, 1, 2, 3}; int[] actual = Method_id_415.PrefixFunction(pattern); Assert.Equal(expected, actual); }
[Fact] public void TestKMPExamplePatternAbracadabra() { string pattern = "abracadabra"; int[] expected = {0, 0, 0, 1, 0, 1, 0, 1, 2, 3, 4}; int[] actual = Method_id_415.PrefixFunction(pattern); Assert.Equal(expected, actual); }
[Fact] public void TestPatternWithResettingAndReIncreasingPrefix() { string pattern = "aabaa"; int[] expected = {0, 1, 0, 1, 2}; int[] actual = Method_id_415.PrefixFunction(pattern); Assert.Equal(expected, actual); }

    }
}
