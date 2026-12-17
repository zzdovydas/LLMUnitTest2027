using Xunit;

namespace focal.Tests
{
    public class Method_id_357Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyPatternReturnsAllMinusOne() { var pattern = ""; var length = 0; var result = Method_id_357.BadCharacterRule(pattern, length); Assert.Equal(256, result.Length); Assert.All(result, value => Assert.Equal(-1, value)); }
[Fact] void TestNegativeLengthReturnsAllMinusOne() { var pattern = "abc"; var length = -1; var result = Method_id_357.BadCharacterRule(pattern, length); Assert.Equal(256, result.Length); Assert.All(result, value => Assert.Equal(-1, value)); }
[Fact] void TestSingleCharacterPatternStoresItsPosition() { var pattern = "q"; var length = 1; var result = Method_id_357.BadCharacterRule(pattern, length); Assert.Equal(256, result.Length); Assert.Equal(0, result['q']); Assert.Equal(-1, result['p']); Assert.Equal(-1, result['r']); }
[Fact] void TestRepeatedCharactersUseRightmostPosition() { var pattern = "aaba"; var length = 4; var result = Method_id_357.BadCharacterRule(pattern, length); Assert.Equal(3, result['a']); Assert.Equal(2, result['b']); Assert.Equal(-1, result['c']); }
[Fact] void TestLengthProcessesOnlyPatternPrefix() { var pattern = "abcdef"; var length = 3; var result = Method_id_357.BadCharacterRule(pattern, length); Assert.Equal(0, result['a']); Assert.Equal(1, result['b']); Assert.Equal(2, result['c']); Assert.Equal(-1, result['d']); Assert.Equal(-1, result['f']); }
[Fact] void TestBoundaryCharactersAreStored() { var pattern = "\0\u00FF"; var length = 2; var result = Method_id_357.BadCharacterRule(pattern, length); Assert.Equal(0, result[0]); Assert.Equal(1, result[255]); Assert.All(result, (value, index) => { if (index != 0 && index != 255) Assert.Equal(-1, value); }); }
[Fact] void TestNullPatternWithZeroLengthReturnsAllMinusOne() { string pattern = null; var result = Method_id_357.BadCharacterRule(pattern, 0); Assert.Equal(256, result.Length); Assert.All(result, value => Assert.Equal(-1, value)); }
[Fact] void TestNullPatternWithPositiveLengthThrowsNullReferenceException() { string pattern = null; var exception = Assert.Throws<NullReferenceException>(() => Method_id_357.BadCharacterRule(pattern, 1)); Assert.NotNull(exception); }
[Fact] void TestLengthBeyondPatternThrowsIndexOutOfRangeException() { var pattern = "abc"; var exception = Assert.Throws<IndexOutOfRangeException>(() => Method_id_357.BadCharacterRule(pattern, 4)); Assert.NotNull(exception); }
[Fact] void TestCharacterBeyondTableThrowsIndexOutOfRangeException() { var pattern = "\u0100"; var exception = Assert.Throws<IndexOutOfRangeException>(() => Method_id_357.BadCharacterRule(pattern, 1)); Assert.NotNull(exception); }

    }
}
