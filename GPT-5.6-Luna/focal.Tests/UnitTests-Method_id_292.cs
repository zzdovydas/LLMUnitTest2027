using Xunit;

namespace focal.Tests
{
    public class Method_id_292Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyInputReturnsEmptyString() { var input = string.Empty; var actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(string.Empty, actual); }
[Fact] void TestSingleCharacterReturnsEmptyString() { var input = "x"; var actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(string.Empty, actual); }
[Fact] void TestUniqueCharactersReturnsEmptyString() { var input = "abcd"; var actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(string.Empty, actual); }
[Fact] void TestSingleDuplicatedCharacterReturnsCharacter() { var input = "abca"; var actual = Method_id_292.FindDupCharsOp(input); Assert.Equal("a", actual); }
[Fact] void TestRepeatedDuplicatedCharacterAppearsOnce() { var input = "aaaa"; var actual = Method_id_292.FindDupCharsOp(input); Assert.Equal("a", actual); }
[Fact] void TestMultipleDuplicatedCharactersPreserveDiscoveryOrder() { var input = "abcabc"; var actual = Method_id_292.FindDupCharsOp(input); Assert.Equal("abc", actual); }
[Fact] void TestCharacterComparisonIsCaseSensitive() { var input = "aAa"; var actual = Method_id_292.FindDupCharsOp(input); Assert.Equal("a", actual); }
[Fact] void TestNullInputThrowsNullReferenceException() { string input = null; System.Action act = () => Method_id_292.FindDupCharsOp(input); Assert.Throws<System.NullReferenceException>(act); }

    }
}
