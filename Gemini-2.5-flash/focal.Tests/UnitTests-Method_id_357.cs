using Xunit;

namespace focal.Tests
{
    public class Method_id_357Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyPatternReturnsAllNegativeOne() { string p = ""; int m = 0; int[] expectedBadChar = new int[256]; Array.Fill(expectedBadChar, -1); int[] actualBadChar = Method_id_357.BadCharacterRule(p, m); Assert.Equal(expectedBadChar, actualBadChar); }
[Fact] public void TestUniqueCharactersCorrectlyMapped() { string p = "abc"; int m = 3; int[] expectedBadChar = new int[256]; Array.Fill(expectedBadChar, -1); expectedBadChar['a'] = 0; expectedBadChar['b'] = 1; expectedBadChar['c'] = 2; int[] actualBadChar = Method_id_357.BadCharacterRule(p, m); Assert.Equal(expectedBadChar, actualBadChar); }
[Fact] public void TestDuplicateCharactersRightmostOccurrence() { string p = "banana"; int m = 6; int[] expectedBadChar = new int[256]; Array.Fill(expectedBadChar, -1); expectedBadChar['b'] = 0; expectedBadChar['a'] = 5; expectedBadChar['n'] = 4; int[] actualBadChar = Method_id_357.BadCharacterRule(p, m); Assert.Equal(expectedBadChar, actualBadChar); }
[Fact] public void TestAllSameCharactersRightmostOccurrence() { string p = "aaaaa"; int m = 5; int[] expectedBadChar = new int[256]; Array.Fill(expectedBadChar, -1); expectedBadChar['a'] = 4; int[] actualBadChar = Method_id_357.BadCharacterRule(p, m); Assert.Equal(expectedBadChar, actualBadChar); }
[Fact] public void TestAsciiBoundaryCharactersMapped() { string p = "\0\xFF"; int m = 2; int[] expectedBadChar = new int[256]; Array.Fill(expectedBadChar, -1); expectedBadChar[0] = 0; expectedBadChar[255] = 1; int[] actualBadChar = Method_id_357.BadCharacterRule(p, m); Assert.Equal(expectedBadChar, actualBadChar); }
[Fact] public void TestMLargerThanPatternLengthThrowsIndexOutOfRangeException() { string p = "a"; int m = 2; Assert.Throws<IndexOutOfRangeException>(() => Method_id_357.BadCharacterRule(p, m)); }
[Fact] public void TestUnicodeCharactersThrowIndexOutOfRangeException() { string p = "你好"; int m = 2; Assert.Throws<IndexOutOfRangeException>(() => Method_id_357.BadCharacterRule(p, m)); }

    }
}
