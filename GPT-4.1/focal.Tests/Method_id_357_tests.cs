using Xunit;

namespace focal.Tests
{
    public class Method_id_357Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BadCharacterRuleWithEmptyPatternReturnsAllMinusOne() { int m = 0; string p = ""; var result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); foreach (var value in result) { Assert.Equal(-1, value); } }
[Fact] public void BadCharacterRuleWithAsciiPatternFindsRightmostPositions() { string p = "ABAC"; int m = 4; var result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(-1, result[68]); Assert.Equal(2, result['A']); Assert.Equal(1, result['B']); Assert.Equal(3, result['C']); }
[Fact] public void BadCharacterRuleWithRepeatedCharactersReturnsRightmostIndex() { string p = "aaaaa"; int m = 5; var result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(4, result['a']); }
[Fact] public void BadCharacterRuleNonAsciiCharacterWorksCorrectly() { string p = "a☺b☺c"; int m = 5; var result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(0, result['a']); Assert.Equal(2, result['b']); Assert.Equal(4, result['c']); int smiley = '☺'; if (smiley < 256) { Assert.Equal(3, result[smiley]); } else { Assert.Equal(-1, result[0]); } }
[Fact] public void BadCharacterRulePatternShorterThanStringLengthThrowsIndexOutOfRange() { string p = "abc"; int m = 4; Assert.Throws<IndexOutOfRangeException>(() => Method_id_357.BadCharacterRule(p, m)); }

    }
}
