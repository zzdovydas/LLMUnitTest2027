using Xunit;

namespace focal.Tests
{
    public class Method_id_510Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_510.Encode(input); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterReturnsCharacterAndOne() { string input = "a"; string result = Method_id_510.Encode(input); Assert.Equal("a1", result); }
[Fact] public void TestNoRepeatingCharacters() { string input = "abc"; string result = Method_id_510.Encode(input); Assert.Equal("a1b1c1", result); }
[Fact] public void TestRepeatingCharactersSimpleCase() { string input = "aa"; string result = Method_id_510.Encode(input); Assert.Equal("a2", result); }
[Fact] public void TestMultipleBlocksOfRepeatingCharacters() { string input = "aaabbc"; string result = Method_id_510.Encode(input); Assert.Equal("a3b2c1", result); }
[Fact] public void TestAllRepeatingCharacters() { string input = "aaaaa"; string result = Method_id_510.Encode(input); Assert.Equal("a5", result); }
[Fact] public void TestMixedCaseAndSpecialCharacters() { string input = "AABBCcc!!"; string result = Method_id_510.Encode(input); Assert.Equal("A2B2C1c2!2", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_510.Encode(input)); }

    }
}
