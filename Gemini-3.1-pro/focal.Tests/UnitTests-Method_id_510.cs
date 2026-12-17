using Xunit;

namespace focal.Tests
{
    public class Method_id_510Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEncodeEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_510.Encode(input); Assert.Equal("", result); }
[Fact] public void TestEncodeSingleCharacterReturnsCharacterAndOne() { string input = "a"; string result = Method_id_510.Encode(input); Assert.Equal("a1", result); }
[Fact] public void TestEncodeMultipleSameCharactersReturnsCharacterAndCount() { string input = "aaaa"; string result = Method_id_510.Encode(input); Assert.Equal("a4", result); }
[Fact] public void TestEncodeMixedCharactersReturnsEncodedString() { string input = "aabbc"; string result = Method_id_510.Encode(input); Assert.Equal("a2b2c1", result); }
[Fact] public void TestEncodeNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_510.Encode(input)); }

    }
}
