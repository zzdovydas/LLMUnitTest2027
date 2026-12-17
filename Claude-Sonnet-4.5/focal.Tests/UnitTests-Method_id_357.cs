using Xunit;

namespace focal.Tests
{
    public class Method_id_357Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsArrayWithNegativeOnes() { string p = ""; int m = 0; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); Assert.All(result, value => Assert.Equal(-1, value)); }
[Fact] internal void TestSingleCharacterPattern() { string p = "a"; int m = 1; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); Assert.Equal(0, result['a']); for (int i = 0; i < 256; i++) { if (i != 'a') { Assert.Equal(-1, result[i]); } } }
[Fact] internal void TestMultipleCharactersPattern() { string p = "abc"; int m = 3; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); Assert.Equal(0, result['a']); Assert.Equal(1, result['b']); Assert.Equal(2, result['c']); }
[Fact] internal void TestPatternWithRepeatingCharacters() { string p = "abcabc"; int m = 6; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); Assert.Equal(3, result['a']); Assert.Equal(4, result['b']); Assert.Equal(5, result['c']); }
[Fact] internal void TestPatternWithSameCharacterRepeated() { string p = "aaaa"; int m = 4; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); Assert.Equal(3, result['a']); }
[Fact] internal void TestPatternWithSpecialCharacters() { string p = "a!@#"; int m = 4; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); Assert.Equal(0, result['a']); Assert.Equal(1, result['!']); Assert.Equal(2, result['@']); Assert.Equal(3, result['#']); }
[Fact] internal void TestPatternWithNumbers() { string p = "123"; int m = 3; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); Assert.Equal(0, result['1']); Assert.Equal(1, result['2']); Assert.Equal(2, result['3']); }
[Fact] internal void TestPatternWithMixedCase() { string p = "AaBbCc"; int m = 6; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); Assert.Equal(0, result['A']); Assert.Equal(1, result['a']); Assert.Equal(2, result['B']); Assert.Equal(3, result['b']); Assert.Equal(4, result['C']); Assert.Equal(5, result['c']); }
[Fact] internal void TestLengthParameterSmallerThanPatternLength() { string p = "abcdef"; int m = 3; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); Assert.Equal(0, result['a']); Assert.Equal(1, result['b']); Assert.Equal(2, result['c']); Assert.Equal(-1, result['d']); Assert.Equal(-1, result['e']); Assert.Equal(-1, result['f']); }
[Fact] internal void TestAllUnprocessedCharactersAreNegativeOne() { string p = "xyz"; int m = 3; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); for (int i = 0; i < 256; i++) { if (i != 'x' && i != 'y' && i != 'z') { Assert.Equal(-1, result[i]); } } }

    }
}
