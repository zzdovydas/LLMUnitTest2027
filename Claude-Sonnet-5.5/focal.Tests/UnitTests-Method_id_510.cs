using Xunit;

namespace focal.Tests
{
    public class Method_id_510Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmpty() { var input = ""; var result = Method_id_510.Encode(input); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterReturnsCharWithCountOne() { var input = "a"; var result = Method_id_510.Encode(input); Assert.Equal("a1", result); }
[Fact] public void TestRepeatedCharactersAreGrouped() { var input = "aaabb"; var result = Method_id_510.Encode(input); Assert.Equal("a3b2", result); }
[Fact] public void TestAllDistinctCharacters() { var input = "abc"; var result = Method_id_510.Encode(input); Assert.Equal("a1b1c1", result); }
[Fact] public void TestAllSameCharacters() { var input = "zzzzz"; var result = Method_id_510.Encode(input); Assert.Equal("z5", result); }
[Fact] public void TestNonAdjacentRepeatsAreNotMerged() { var input = "aabaa"; var result = Method_id_510.Encode(input); Assert.Equal("a2b1a2", result); }
[Fact] public void TestDigitCharacters() { var input = "112"; var result = Method_id_510.Encode(input); Assert.Equal("1221", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_510.Encode(input)); }

    }
}
